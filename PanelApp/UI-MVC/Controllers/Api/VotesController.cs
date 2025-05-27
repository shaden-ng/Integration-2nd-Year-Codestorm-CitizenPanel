using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.Util;
using PanelApp.BL.MeetingManager;
using PanelApp.UI.Web.Models.Dto;

namespace PanelApp.UI.Web.Controllers.Api
{
    [ApiController]
    [Route("api/votes")]
    public class VotesController : ControllerBase
    {
        private readonly IMeetingManager _meetingManager;

        public VotesController(IMeetingManager meetingManager)
        {
            _meetingManager = meetingManager;
        }

        [HttpPost]
        public IActionResult AddVote(VoteDto voteDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!Enum.TryParse(voteDto.VoteType, out VoteDetailType voteDetailType)) 
                return BadRequest("Ongeldig stemtype");
            
            try
            {
                var voteOption = _meetingManager.GetVoteOptionWithVotes(voteDto.Id);
                var vote = _meetingManager.AddVote(voteDto.PanelMember, voteOption, voteDto.Amount, voteDetailType);
                return Ok(new { voteType = vote.VoteDetailType, amount = vote.Amount });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message); 
            }
            catch (Exception)
            {
                return StatusCode(500, "Er is een fout opgetreden bij het stemmen.");
            }
        }
    }
}