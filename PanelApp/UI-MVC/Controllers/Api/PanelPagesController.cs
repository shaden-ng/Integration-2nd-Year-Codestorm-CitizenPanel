using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;
using PanelApp.BL.MeetingManager;
using PanelApp.BL.UserManager;
using PanelApp.UI.Web.Models.Dto;
using File = PanelApp.BL.Domain.meeting.File;


namespace PanelApp.UI.Web.Controllers.Api;

[ApiController]
[Route("api/PanelPages")]
public class PanelPagesController : ControllerBase
{
    private readonly IUserManager _userManager;
    private readonly IMeetingManager _meetingManager;

    public PanelPagesController(IUserManager userManager, IMeetingManager meetingManager)
    {
        _userManager = userManager;
        _meetingManager = meetingManager;
    }

    [HttpPost("Vote")]
    public IActionResult AddVote(VoteDto voteDto)
    {
        if (!Enum.TryParse(voteDto.VoteType, out VoteDetailType voteDetailType)) return BadRequest("Ongeldig stemtype");

        var voteOption = _meetingManager.GetVoteOptionWithVotes(voteDto.Id);
        var vote = _meetingManager.AddVote(voteDto.PanelMember, voteOption, voteDto.Amount, voteDetailType);
        return Ok(
            new VoteDto { 
                VoteType = vote.VoteDetailType.ToString(), 
                Amount = vote.Amount });
    }
    
    //[Authorize(Roles = "organization,panelmember")]
    [HttpPost("Upload")]
    public async Task<IActionResult> Upload(List<IFormFile> files, long meetingId)
    {
        Console.WriteLine("UPLOAD CALLED");
        Console.WriteLine(meetingId);
        meetingId = 1;
        var combinedContent = new StringBuilder();
        //var i = 0;
        Meeting meeting = _meetingManager.GetMeeting(meetingId);
        if (meeting.Files == null)
        {
            meeting.Files = new List<File>();
        }
        foreach (var file in files)
        {
            if (file.Length > 0)
            {
                Console.WriteLine(file.FileName);
                //i++;
                //using var reader = new StreamReader(file.OpenReadStream());
                //string content = await reader.ReadToEndAsync();
                
                //Turning files into strings for summarizing
                //combinedContent.AppendLine($"--- Inhoud File {i} ---\n");
                //combinedContent.AppendLine(content + "\n\n");
                
                //Saving files to a reports directory
                string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/reports");
                if (!Directory.Exists(uploadDir))
                {
                    Directory.CreateDirectory(uploadDir);
                }
                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine(uploadDir, fileName);
                await using var fileStream = new FileStream(filePath, FileMode.Create);
                await file.CopyToAsync(fileStream);
                //Adding files to Meeting
                File uploadedFile = new File
                {
                    Name = file.FileName,
                    Path = uploadDir + '/' + fileName
                };
                meeting.Files.Add(uploadedFile);
            }
        }
        //DISABLE THE SUMMARIZE WHEN TESTING.
        //meeting.Summary = "# Conpositum longum est deum et reque remittant\n\n## Prosecta nil silvas aetas seque fugiamus iuvere\n\nLorem markdownum Achivis. Et solutis matris.\n\n> Suis tota quam in Venus maris furori feror. *Meta quos vivatis*; et trahit\n> nomen veste locus! Nec ut motu erit pueri videnda, rege, mariti nec **qui**,\n> equos tua, igitur. Cohors et posset *quidquid coniectum omnibus* maxima:\n> inscriptum ego. Vidit voce, atras sine, Memnonis Phrygia honore inmunitamque\n> Venus vera sis aut cuspis vanam.\n\n## Odoriferae cumulum nempe extremum caruerunt erat";
        //meeting.Summary = await _meetingManager.SummarizeTextFilesWithAi(combinedContent.ToString()); 
        _meetingManager.UpdateMeeting(meeting);
        var panel = _meetingManager.GetPanelFromMeeting(meetingId);
        return Ok();
    }
    
    //[Authorize (Roles = "organization")]
    [HttpPost("Summarize")]
    public async Task<IActionResult> Summarize(long meetingId)
    {
        Meeting meeting = _meetingManager.GetMeetingWithFiles(meetingId);
        var combinedContent = new StringBuilder();
        var i = 0;
        if (meeting.Files.IsNullOrEmpty())
        {
            return NoContent();
        }
        foreach (var filePath in meeting.Files)
        {
            if (!System.IO.File.Exists(filePath.Path))
            {
                return NotFound($"File not found: ${filePath.Path}");
            }
            using (var reader = new StreamReader(filePath.Path)) //Preparing file data to be uploaded.
            {
                i++;
                var content = await reader.ReadToEndAsync();
                combinedContent.AppendLine($"--- Inhoud File {i} ---\n");
                combinedContent.AppendLine(content + "\n\n");
            }
        }
        //meeting.Summary = await _meetingManager.SummarizeTextFilesWithAi(combinedContent.ToString());
        meeting.Summary = "# Conpositum longum est deum et reque remittant\n\n## Prosecta nil silvas aetas seque fugiamus iuvere\n\nLorem markdownum Achivis. Et solutis matris.\n\n> Suis tota quam in Venus maris furori feror. *Meta quos vivatis*; et trahit\n> nomen veste locus! Nec ut motu erit pueri videnda, rege, mariti nec **qui**,\n> equos tua, igitur. Cohors et posset *quidquid coniectum omnibus* maxima:\n> inscriptum ego. Vidit voce, atras sine, Memnonis Phrygia honore inmunitamque\n> Venus vera sis aut cuspis vanam.\n\n## Odoriferae cumulum nempe extremum caruerunt erat";
        _meetingManager.UpdateMeeting(meeting);
        return Ok(meeting.Summary);
    }

    [HttpGet("Summary")]
    public IActionResult GetMeetingSummary(long meetingId)
    {
        Meeting meeting = _meetingManager.GetMeeting(meetingId);
        return Ok(meeting.Summary);
    }
}