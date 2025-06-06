using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.Util;
using PanelApp.BL.MeetingManager;
using PanelApp.BL.UserManager;
using PanelApp.UI.Web.Models.Dto;
using PanelApp.UI.Web.Models.Dto.Meeting;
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
/*
    [Authorize(Roles = "organization")]
    [HttpPost("Summarize")]
    public async Task<IActionResult> Summarize(long meetingId)
    {
        var meeting = _meetingManager.GetMeetingWithFiles(meetingId);
        if (!string.IsNullOrWhiteSpace(meeting.Summary))
            return Ok("Summary already exists. No action taken.");

        if (meeting.Files == null || !meeting.Files.Any())
            return NoContent();

        var combinedContent = new StringBuilder();
        int i = 0;

        foreach (var file in meeting.Files)
        {
            try
            {
                i++;
                string content;

                if (file.Path.StartsWith("http")) 
                {
                    using var client = new HttpClient();
                    content = await client.GetStringAsync(file.Path);
                }
                else 
                {
                    var absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", file.Path.TrimStart('/'));
                    if (!System.IO.File.Exists(absolutePath))
                        return NotFound($"Lokaal bestand niet gevonden: {absolutePath}");

                    using var reader = new StreamReader(absolutePath);
                    content = await reader.ReadToEndAsync();
                }

                combinedContent.AppendLine($"--- Inhoud File {i} ---\n");
                combinedContent.AppendLine(content + "\n\n");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Fout bij lezen van bestand '{file.Name}': {ex.Message}");
            }
        }

        meeting.Summary = await _meetingManager.SummarizeTextFilesWithAi(combinedContent.ToString());
        _meetingManager.UpdateMeeting(meeting);
        return Ok(meeting.Summary);
    }
*/
    [Authorize(Roles = "organization")]
    [HttpPost("Summarize")]
    public async Task<IActionResult> Summarize(long meetingId)
    {
        var meeting = _meetingManager.GetMeetingWithFiles(meetingId);
        if (!string.IsNullOrWhiteSpace(meeting.Summary))
            return Ok("Summary already exists. No action taken.");

        if (meeting.Files == null || !meeting.Files.Any())
            return NoContent();

        var combinedContent = new StringBuilder();
        int i = 0;

        foreach (var file in meeting.Files)
        {
            try
            {
                // Alleen .txt bestanden toelaten
                if (!file.Path.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                    continue;

                i++;
                string content;

                if (file.Path.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    using var client = new HttpClient();
                    content = await client.GetStringAsync(file.Path); // GCS download (publiek)
                }
                else
                {
                    var absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", file.Path.TrimStart('/'));
                    if (!System.IO.File.Exists(absolutePath))
                        return NotFound($"Lokaal bestand niet gevonden: {absolutePath}");

                    using var reader = new StreamReader(absolutePath);
                    content = await reader.ReadToEndAsync();
                }

                combinedContent.AppendLine($"--- Inhoud File {i} ---\n");
                combinedContent.AppendLine(content + "\n\n");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Fout bij lezen van bestand '{file.Name}': {ex.Message}");
            }
        }

        meeting.Summary = await _meetingManager.SummarizeTextFilesWithAi(combinedContent.ToString());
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