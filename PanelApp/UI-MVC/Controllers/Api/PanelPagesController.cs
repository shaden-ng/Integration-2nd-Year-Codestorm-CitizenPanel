using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.meetingManager;
using PanelApp.BL.Domain.meeting;
using PanelApp.UI.Web.Models.Dto;

namespace PanelApp.UI.Web.Controllers.Api;

[ApiController]
[Route("api/votes")]
public class PanelPagesController : ControllerBase
{
    private readonly IMeetingManager _meetingManager;

    public PanelPagesController(IMeetingManager meetingManager)
    {
        _meetingManager = meetingManager;
    }
    
    [Authorize(Roles = "panelmember")]
    [HttpPost]
    public IActionResult AddVote(VoteDto voteDto)
    {
        var voteOption = _meetingManager.GetVoteOptionWithVotes(voteDto.Id);
        //TODO vote linken met voteoption
        var vote = _meetingManager.AddVote(voteDto.PanelMember, voteOption, voteDto.Amount, voteDto.VoteType);
        
        return Ok(new VoteDto
        {
            VoteType = vote.VoteType,
            Amount = vote.Amount
        });
    }

}