using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.util;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.panelManager;
using PanelApp.BL.userManager;
using PanelApp.UI.Web.Models.Dto;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("/api/[controller]")]
[ApiController]
public class InvitationsController : ControllerBase
{
    private readonly IInvitationManager _invitationManager;
    private readonly IPanelManager _panelManager;
    private readonly IUserManager _userManager;
    private readonly ILogger<InvitationsController> _logger;

    public InvitationsController(IInvitationManager invitationManager, ILogger<InvitationsController> logger, IPanelManager panelManager, IUserManager userManager)
    {
        _invitationManager = invitationManager;
        _logger = logger;
        _panelManager = panelManager;
        _userManager = userManager;
    }
    
    [Authorize (Roles = "admin")]
    [HttpPost]
    public IActionResult CreateInvitation([FromBody] CreateInvitationDto invitationDto)
    {
        if (invitationDto == null)
        {
            _logger.LogError("Invitation DTO is null");
            return BadRequest("invitation DTO is null.");
        }

        try
        {
            var invitation = new Invitation
            {
                Panel = _panelManager.GetPanel(invitationDto.PanelId),
                Candidate = _userManager.GetCandidateById(invitationDto.CandidateId),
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
            invitation.Url = $"https://localhost:5097/Participate/SecurityCheck";   
            _invitationManager.AddInvitation(invitation);
            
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