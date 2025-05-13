using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Emailmanager;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PanelApp.BL;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.panelManager;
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
    }
    
    [HttpPost]
    public async Task<IActionResult> AddNewInvitation(NewInvitationDto newInvitationDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }
        
        // var panel = _panelManager.GetPanel(newInvitationDto.PanelId); 
        
        var createdInvitation = _invitationManager.AddInvitation(newInvitationDto.PanelMemberAmount
            ,newInvitationDto.PanelId, newInvitationDto.Period.StartDate, newInvitationDto.Period.EndDate, newInvitationDto.Status/*,dictionary*/);
            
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
    
    [HttpGet] //TODO CHECK IF NEEDED [HTTPGET]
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