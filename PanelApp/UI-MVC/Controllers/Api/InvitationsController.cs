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
    public async Task<IActionResult> CreateInvitation(NewInvitationDto newInvitationDto)
    {
        // Add new Invitation using data from body
        var createdInvitation = _invitationManager.AddInvitation(newInvitationDto.CandidateId,
            newInvitationDto.PanelId, newInvitationDto.Period.StartDate, newInvitationDto.Period.EndDate, newInvitationDto.Status);
            
        string recipientEmail1 = "partybeast690@gmail.com";
        string recipientEmail2 = "ka.leung@student.kdg.be";
        await _emailManager.SendEmail(recipientEmail2, createdInvitation);

        return CreatedAtAction("GetOneInvitation"
            , new InvitationDto 
            {
                Id = createdInvitation.Id,
                SecurityCode = createdInvitation.SecurityCode,
                Url = createdInvitation.Url,
                Status = createdInvitation.Status.ToString(),
                QrCode = createdInvitation.QrCode
            });
    }
    
    public ActionResult<InvitationDto> GetOneInvitation(int invitationId)
    {
        var invitation = _invitationManager.GetInvitationById(invitationId);
        if (invitation == null)
        {
            return NotFound();   
        }
        // Map to a PerformanceDto object
        return Ok(new InvitationDto
        {
            Id = invitation.Id,
            SecurityCode = invitation.SecurityCode,
            Url = invitation.Url,
            QrCode = invitation.QrCode,
        });
    }

}