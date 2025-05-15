using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Emailmanager;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.PanelManager;
using PanelApp.UI.Web.Models.Dto;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("/api/[controller]")]
[ApiController]
[Authorize(Roles = "organization")]
public class InvitationsController : ControllerBase
{
    private readonly IInvitationManager _invitationManager;
    private readonly IEmailManager _emailManager;
    private readonly IPanelManager _panelManager;
    
    public InvitationsController(IInvitationManager invitationManager, IEmailManager emailManager, IPanelManager panelManager)
    {
        _invitationManager = invitationManager;
        _emailManager = emailManager;
        _panelManager = panelManager;
    }
    
    [HttpPost("Panel/{panelId}/SendInvitations")]
    [Authorize]
    public async Task<IActionResult> AddNewInvitations(long panelId, NewInvitationDto newInvitationDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }
        
        // var panel = _panelManager.GetPanel(newInvitationDto.PanelId); 
        
        var createdInvitation = _invitationManager.AddInvitation(newInvitationDto.CandidateAmount
            ,panelId, newInvitationDto.Period.StartDate, newInvitationDto.Period.EndDate, newInvitationDto.Status);
            
        // string recipientEmail1 = "partybeast690@gmail.com";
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
    
    [HttpGet("{panelId}")]
    public ActionResult<InvitationDto> GetOneInvitation(int invitationId)
    {
        var invitation = _invitationManager.GetInvitation(invitationId);
        if (invitation == null)
        {
            return NotFound();   
        }
        return Ok(new InvitationDto
        {
            Id = invitation.Id,
            SecurityCode = invitation.SecurityCode,
            Url = invitation.Url,
            QrCode = invitation.QrCode,
        });
    }
}