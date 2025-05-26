
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.Util;
using PanelApp.BL.MeetingManager;
using PanelApp.BL.UserManager;
using PanelApp.UI.Web.Models.Dto;

namespace PanelApp.UI.Web.Controllers.Api;

[ApiController]
[Route("api/votes")]
public class PanelPagesController : ControllerBase
{
    private readonly IUserManager _userManager;
    private readonly IMeetingManager _meetingManager;

    public PanelPagesController(IUserManager userManager, IMeetingManager meetingManager)
    {
        _userManager = userManager;
        _meetingManager = meetingManager;
    }
    
    [Authorize(Roles = "panelmember")]
    [HttpPost]
    public IActionResult AddVote(VoteDto voteDto)
    {
        if (!Enum.TryParse(voteDto.VoteType, out VoteDetailType voteDetailType)) 
            return BadRequest("Ongeldig stemtype");

        try
        {
            var voteOption = _meetingManager.GetVoteOptionWithVotes(voteDto.Id);
            var vote = _meetingManager.AddVote(voteDto.PanelMember, voteOption, voteDto.Amount, voteDetailType);
            return Ok(
                new VoteDto
                {
                    VoteType = vote.VoteDetailType.ToString(),
                    Amount = vote.Amount
                });
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Je hebt al gestemd op deze aanbeveling.");
        }
    }
}