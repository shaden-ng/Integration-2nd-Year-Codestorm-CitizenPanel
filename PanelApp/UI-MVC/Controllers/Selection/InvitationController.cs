using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.EmailManager;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.PanelManager;
using PanelApp.UI.Web.Models.Dto;
using PanelApp.UI.Web.Models.Dto.Selection;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PanelApp.UI.Web.Controllers.Selection;

[Route("Panel/{panelId}/")]
public class InvitationController : Controller
{
    private readonly IPanelManager _panelManager;
    private readonly IInvitationManager _invitationManager;
    private readonly IEmailManager _emailManager;
    private readonly ICriteriaManager _criteriaManager;

    public InvitationController(IPanelManager panelManager, IInvitationManager invitationManager,
        IEmailManager emailManager, ICriteriaManager criteriaManager)
    {
        _panelManager = panelManager;
        _invitationManager = invitationManager;
        _emailManager = emailManager;
        _criteriaManager = criteriaManager;
    }


    [HttpGet("DownloadInvitationsPdf")]
    [Authorize]
    public IActionResult AddInvitation(long panelId)
    {
        ViewBag.PanelId = panelId;
        return View();
    }

    [HttpPost("DownloadInvitationsPdf")]
    [Authorize]
    public async Task<IActionResult> DownloadInvitationsPdf(long panelId, NewInvitationDto newInvitationDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        // var panel = _panelManager.GetPanel(newInvitationDto.PanelId); 
        // string recipientEmail2 = "mark.ng@student.kdg.be";
        var createdInvitations = new List<InvitationDto>();
        var periodStartUtc = DateTime.SpecifyKind(newInvitationDto.Period.StartDate, DateTimeKind.Utc);
        var periodEndUtc = DateTime.SpecifyKind(newInvitationDto.Period.EndDate, DateTimeKind.Utc);
        
        for (int i = 0; i < newInvitationDto.CandidateAmount; i++)
        {
            var createdInvitation = _invitationManager.AddInvitation(
                panelId,
                periodStartUtc,
                periodEndUtc,
                newInvitationDto.KnownCharacteristic);
            // await _emailManager.SendEmail(recipientEmail2, createdInvitation);

            createdInvitations.Add(new InvitationDto
            {
                Id = createdInvitation.Id,
                SecurityCode = createdInvitation.SecurityCode,
                Url = createdInvitation.Url,
                Status = createdInvitation.Status.ToString(),
                Period = createdInvitation.Period,
                QrCodeBase64 = Convert.ToBase64String(createdInvitation.QrCode)
            });
        }

        QuestPDF.Settings.License = LicenseType.Community;
        var pdfBytes = GenerateInvitationsPdf(createdInvitations);
        return File(pdfBytes, "application/pdf", "invitations.pdf");
    }


    private byte[] GenerateInvitationsPdf(List<InvitationDto> invitations)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(20);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Content()
                    .Column(col =>
                    {
                        foreach (var invitation in invitations)
                        {
                            col.Item().PaddingBottom(20).Row(row =>
                            {
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().Text(
                                        $"Beste,\n\nMet plezier nodigen we jouw graag uit voor onze panel. Bent u geïnteresseerd? Scan dan de QR code met je GSM of neem deel via de onderstaande link en voer je beveiligingscode in.");
                                    c.Item().Text(
                                        $"Deze unieke code dient enkel door U gebruikt te worden. Het delen van deze code met iemand anders is niet toegestaan.");
                                    c.Item().Text(
                                        $"Deze uitnodiging is enkel geldig tussen {invitation.Period.StartDate:dd/MM/yyyy} en {invitation.Period.EndDate:dd/MM/yyyy}.");
                                    c.Item().Text(text =>
                                    {
                                        text.Span("\nLink: ");
                                        text.Hyperlink("https://codestorm.be/Participate/SecurityCheck",
                                            "https://codestorm.be//Participate/SecurityCheck");
                                        text.Span($"\nBeveiligingcode: '{invitation.SecurityCode}'");
                                    });
                                });
                                row.ConstantItem(150).Image(Convert.FromBase64String(invitation.QrCodeBase64));
                            });
                        }
                    });
            });
        });
        return document.GeneratePdf();
    }
}