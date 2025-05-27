using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.Util;
using PanelApp.BL.MeetingManager;
using PanelApp.BL.UserManager;
using PanelApp.UI.Web.Models.Dto;
using File = PanelApp.BL.Domain.Meeting.File;
using Microsoft.AspNetCore.Hosting;
using PanelApp.BL.CloudStorageManager;



namespace PanelApp.UI.Web.Controllers.Api;

[ApiController]
[Route("api/PanelPages")]
public class PanelPagesController : ControllerBase
{
    private readonly IUserManager _userManager;
    private readonly IMeetingManager _meetingManager;
    private readonly IWebHostEnvironment _env;
    private readonly ICloudStorageService _cloudStorageService;

    public PanelPagesController(IUserManager userManager, IMeetingManager meetingManager, IWebHostEnvironment env,
        ICloudStorageService cloudStorageService)
    {
        _userManager = userManager;
        _meetingManager = meetingManager;
        _env = env;
        _cloudStorageService = cloudStorageService;
    }

    [HttpPost("Vote")]
    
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
    
    [Authorize(Roles = "organization")]
    [HttpPost("Upload")]
    public async Task<IActionResult> Upload(List<IFormFile> files, [FromQuery] long meetingId)
    {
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
        _meetingManager.UpdateMeeting(meeting);
        return Ok();
    }
    
  
  /*
  [Authorize(Roles = "organization")]
  [HttpPost("Upload")]
  public async Task<IActionResult> Upload(List<IFormFile> files, [FromQuery] long meetingId)
  {
      Meeting meeting = _meetingManager.GetMeeting(meetingId);
      if (meeting.Files == null)
          meeting.Files = new List<File>();

      foreach (var file in files)
      {
          if (file.Length > 0)
          {
              var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
              var contentType = file.ContentType;
              string fileUrl;

              var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
              if (isDevelopment)
              {
                  // Lokale opslag
                  var folder = "uploads/reports";
                  var uploadDir = Path.Combine(_env.WebRootPath, folder);
                  if (!Directory.Exists(uploadDir))
                      Directory.CreateDirectory(uploadDir);

                  var filePath = Path.Combine(uploadDir, fileName);
                  using var stream = new FileStream(filePath, FileMode.Create);
                  await file.CopyToAsync(stream);
                  fileUrl = $"/{folder}/{fileName}";
              }
              else
              {
                  // Google Cloud Storage
                  using var memoryStream = new MemoryStream();
                  await file.CopyToAsync(memoryStream);
                  memoryStream.Position = 0;
                  var objectKey = await _cloudStorageService.UploadFileAsync(memoryStream, fileName, contentType);
                  fileUrl = _cloudStorageService.GetFileUrl(objectKey);
              }

              var uploadedFile = new File
              {
                  Name = file.FileName,
                  Path = fileUrl
              };
              meeting.Files.Add(uploadedFile);
          }
      }

      _meetingManager.UpdateMeeting(meeting);
      return Ok();
  }
  */

    [Authorize (Roles = "organization")]
    [HttpPost("Summarize")]
    public async Task<IActionResult> Summarize(long meetingId)
    {
        Meeting meeting = _meetingManager.GetMeetingWithFiles(meetingId);
        if (!meeting.Summary.IsNullOrEmpty())
        {
            return Ok("Summary already exists. No action taken.");
        }
        if (meeting.Files.IsNullOrEmpty())
        {
            return NoContent();
        }
        var combinedContent = new StringBuilder();
        var i = 0;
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
        meeting.Summary = await _meetingManager.SummarizeTextFilesWithAi(combinedContent.ToString());
        //meeting.Summary = "# Conpositum longum est deum et reque remittant\n\n## Prosecta nil silvas aetas seque fugiamus iuvere\n\nLorem markdownum Achivis. Et solutis matris.\n\n> Suis tota quam in Venus maris furori feror. *Meta quos vivatis*; et trahit\n> nomen veste locus! Nec ut motu erit pueri videnda, rege, mariti nec **qui**,\n> equos tua, igitur. Cohors et posset *quidquid coniectum omnibus* maxima:\n> inscriptum ego. Vidit voce, atras sine, Memnonis Phrygia honore inmunitamque\n> Venus vera sis aut cuspis vanam.\n\n## Odoriferae cumulum nempe extremum caruerunt erat";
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