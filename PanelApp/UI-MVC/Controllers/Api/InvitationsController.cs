using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.util;
using PanelApp.BL.InvitationManager;
using PanelApp.UI.Web.Models.Dto;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("/api/[controller]")]
[ApiController]
public class InvitationsController : ControllerBase
{
    private readonly IInvitationManager _invitationManager;
    private readonly ILogger<InvitationsController> _logger;
    private readonly IEmailManager _emailManager;

    public InvitationsController(IInvitationManager invitationManager, ILogger<InvitationsController> logger, IEmailManager emailManager)
    {
        _invitationManager = invitationManager;
        _logger = logger;
        _emailManager = emailManager;
    }
    
    [Authorize(Roles = "admin")]
    [HttpPost]
    public async Task<IActionResult> CreateInvitation(CreateInvitationDto invitationDto)
    {
        if (invitationDto == null)
        {
            _logger.LogError("Invitation DTO is null");
            return BadRequest("Invitation DTO is null.");
        }

        try
        {
            var invitation = new Invitation
            {
                PanelId = invitationDto.PanelId,
                CandidateId = invitationDto.CandidateId,
                LotteryId = invitationDto.LotteryId,
                Period = new Period
                {
                    StartDate = invitationDto.Period.StartDate,
                    EndDate = invitationDto.Period.EndDate,
                },
                Status = Enum.TryParse(invitationDto.Status, out Status status)
                    ? status
                    : throw new ArgumentException("Invalid status value")
            };

            // invitation.Url = $"https://codestorm.be/Participate/SecurityCheck";   
            invitation.Url = $"https://localhost:5097/Participate/SecurityCheck"; 
            _invitationManager.AddInvitation(invitation);

            string htmlMessage = $@"
    <html>
    <body>
        <h3>Your Invitation</h3>
        <p>Click the link below to access your invitation:</p>
        <a href='{invitation.Url}'>Go to Invitation</a>
        <p><strong>Security Code:</strong> {invitation.SecurityCode}</p>
        <h4>QR Code:</h4>
        <img src='data:image/png;base64,{Convert.ToBase64String(invitation.QrCode)}' alt='QR Code' />
    </body>
    </html>
";
            
            var recipientEmail = "partybeast690@gmail.com";
            var subject = "";
            await _emailManager.Execute(recipientEmail, subject, htmlMessage);
            return Ok(new
            {
                InvitationId = invitation.Id,
                QrCode = Convert.ToBase64String(invitation.QrCode),
                Url = invitation.Url,
                SecurityCode = invitation.SecurityCode
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Internal server error while creating invitation.");
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}