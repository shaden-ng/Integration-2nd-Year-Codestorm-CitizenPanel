using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    public InvitationsController(IInvitationManager invitationManager, ILogger<InvitationsController> logger)
    {
        _invitationManager = invitationManager;
        _logger = logger;
    }
    
    [Authorize (Roles = "admin")]
    [HttpPost]
    public IActionResult CreateInvitation(NewInvitationDto newInvitationDto)
    {
        // Add new Invitation using data from body
        var createdInvitation = _invitationManager.AddInvitation(newInvitationDto.CandidateId,
            newInvitationDto.PanelId, newInvitationDto.Period.StartDate, newInvitationDto.Period.EndDate, newInvitationDto.Status);
            
        
        return CreatedAtAction("GetOneInvitation"
            , new InvitationDto 
        {
            Id = createdInvitation.Id,
            SecurityCode = createdInvitation.SecurityCode,
            Url = createdInvitation.Url,
            Status = createdInvitation.Status.ToString(),
            QrCode = createdInvitation.QrCode
            // QrCode = Convert.ToBase64String(createdInvitation.QrCode),
            // InvitationId = invitation.Id,
            // QrCode = Convert.ToBase64String(invitation.QrCode),
            // Url = invitation.Url,
            // SecurityCode = invitation.SecurityCode
        });
        
        // if (newInvitationDto == null)
        // {
        //     _logger.LogError("Invitation DTO is null");
        //     return BadRequest("invitation DTO is null.");
        // }
        // try
        // {
        //     var invitation = new Invitation
        //     {
        //         PanelId = newInvitationDto.PanelId,
        //         CandidateId = invitationDto.CandidateId,
        //         LotteryId = invitationDto.LotteryId,
        //         Period = new Period
        //         {
        //             StartDate = newInvitationDto.Period.StartDate,
        //             EndDate = newInvitationDto.Period.EndDate,
        //         },
        //         Status = Enum.TryParse(newInvitationDto.Status, out Status status)
        //             ? status
        //             : throw new ArgumentException("Invalid status value")
        //     };
        //     invitation.Url = $"https://localhost:5097/Participate/SecurityCheck";   
        //     _invitationManager.AddInvitation(invitation);
        //     
        //     return Ok(new
        //     {
        //         InvitationId = invitation.Id,
        //         QrCode = Convert.ToBase64String(invitation.QrCode),
        //         Url = invitation.Url,
        //         SecurityCode = invitation.SecurityCode
        //     });
        // }
        // catch (Exception ex)
        // {
        //     _logger.LogError(ex, "Internal server error while creating invitation.");
        //     return StatusCode(500, $"Internal server error: {ex.Message}");
        // }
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
            // // Status = invitation.Status,
            // // Panel = invitation.Panel,
            // SongTitle = invitation.Song.Title,
            // PerformanceDate = invitation.PerformanceDate
        });
    }
}