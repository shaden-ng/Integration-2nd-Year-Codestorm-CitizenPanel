using System.Text;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;
using PanelApp.BL.MeetingManager;
using PanelApp.BL.PanelManager;
using PanelApp.BL.PostManager;
using PanelApp.UI.Web.Models;
using File = PanelApp.BL.Domain.meeting.File;

namespace PanelApp.UI.Web.Controllers;

//onnodige code weghalen later
// als ik bij aanbevelingen bij tijdlijn toevoegd, bv 3 recommendations en 2 steps,
// ik voeg 1 recommendaton bij stap 1 en 1 recommendation bij stap 2 dan =>
// edittimeline ik voeg 1 recommendation toe bij 1 van de stappen dan zal de andere recommendation vrijgegeven worden
public class PanelPageController : Controller
{
    private readonly IMeetingManager _meetingManager;
    private readonly IPanelManager _panelManager;
    private readonly IPostManager _postManager;
    private ILogger<PanelPageController> _logger;
    private readonly GeoDataService _geoDataService;

    public PanelPageController(IMeetingManager meetingManager, IPanelManager panelManager, IPostManager postManager,
        ILogger<PanelPageController> logger, GeoDataService geoDataService)
    {
        _meetingManager = meetingManager;
        _panelManager = panelManager;
        _postManager = postManager;
        _logger = logger;
        _geoDataService = geoDataService;
    }
    
    [HttpGet]
    public IActionResult Index(long panelId)
    {
        var panel = _panelManager.GetPanelWithPanelPage(panelId);
        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(panel.PanelPage.Id);
        return View(panelPage);
    }

    [Authorize(Roles = "organization, admin")]
    [HttpGet]
    public IActionResult AddPanelPage(long panelId)
    {
        var panel = _panelManager.GetPanelWithPanelPage(panelId);
        return View(new NewPanelPageViewModel
            { PanelId = panelId, PanelName = panel.Name, PanelDescription = panel.Description });
        return View(new NewPanelPageViewModel { PanelId = panelId, PanelName = panel.Name, PanelDescription = panel.Description});
    }
    
    [HttpGet]
    public IActionResult PanelPage(long id)
    {
        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(id);
        return View(panelPage);
    }

    [HttpGet]
    public IActionResult PanelMembers(long panelId)
    {
        var panel = _panelManager.GetPanelWithReservees(panelId);
        return View(panel);
    }
    
    [Authorize(Roles = "organization, admin")]
    [HttpGet]
    public IActionResult AddRecommendation(long panelId)
    {
        var panel = _panelManager.GetPanelWithPanelPage(panelId);
        return View(new NewPanelPageViewModel
        { 
            PanelId = panelId, 
            PanelName = panel.Name, 
            PanelDescription = panel.Description,
            PanelPageId = panel.PanelPage.Id
        });
    }

    [Authorize(Roles = "organization, admin")]
    [HttpPost]
    public IActionResult AddPanelPage(NewPanelPageViewModel panelPage)
    {
        if (!ModelState.IsValid)
        {
            var panel = _panelManager.GetPanelWithPanelPage(panelPage.PanelId);
            if (panel != null)
            {
                panelPage.PanelName = panel.Name;
                panelPage.PanelDescription = panel.Description;
            }
            return View(panelPage);
        }
        
        var createdPanelPage =
            _meetingManager.AddPanelPage(panelPage.PanelId, panelPage.Status, new List<Recommendation>());
        
        try
        {
            if (panelPage.Recommendations != null)
            {
                foreach (var rec in panelPage.Recommendations)
                {
    
                    var period = new Period
                    {
                        StartDate = DateTime.SpecifyKind(rec.Period.StartDate, DateTimeKind.Utc),
                        EndDate = DateTime.SpecifyKind(rec.Period.EndDate, DateTimeKind.Utc)

                    };
    
                    var recommendation = _meetingManager.AddRecommendation(rec.Title, rec.Description, Status.OPEN,
                        new List<VoteOption>(), createdPanelPage, rec.SelectedVoteOptionType, period, rec.IsPublic);
                    _meetingManager.AddVoteOption(recommendation.Id);
                }
            }
        }
        catch (ValidationException ex)
        {
            var errorMessages = ex.Message.Split('|');
            foreach (var errorMessage in errorMessages)
            {
                ModelState.AddModelError("", errorMessage);
                return View(panelPage);
            }
        }
        return RedirectToAction("Index", new { panelId = panelPage.PanelId });
    }
    
    [Authorize(Roles = "organization, admin")]
    [HttpPost]
    public IActionResult AddRecommendation(NewPanelPageViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var panelPage = _meetingManager.GetPanelPage(model.PanelPageId);
        
            foreach (var rec in model.Recommendations)
            {
                var period = new Period
                {
                    StartDate = DateTime.SpecifyKind(rec.Period.StartDate, DateTimeKind.Utc),
                    EndDate = DateTime.SpecifyKind(rec.Period.EndDate, DateTimeKind.Utc)
                };

                var recommendation = _meetingManager.AddRecommendation(rec.Title, rec.Description, Status.OPEN, 
                    new List<VoteOption>(), panelPage, rec.SelectedVoteOptionType, period, rec.IsPublic);
                
                _meetingManager.AddVoteOption(recommendation.Id);
            }

            return RedirectToAction("Index", new { panelId = model.PanelId });
        }
        catch (ValidationException ex)
        {
            var errorMessages = ex.Message.Split('|');
            foreach (var errorMessage in errorMessages)
            {
                ModelState.AddModelError("", errorMessage);
            }
            return View(model);
        }
    }

    [Authorize(Roles = "organization,admin")]
    [HttpDelete]
    public IActionResult DeleteRecommendation(long id)
    {
        try
        {
            _meetingManager.DeleteRecommendation(id);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting recommendation");
            return StatusCode(500, "Er is een fout opgetreden bij het verwijderen van de aanbeveling.");
        }
    }
    
    [Authorize(Roles = "organization,admin")]
    [HttpGet]
    public IActionResult EditRecommendation(long id)
    {
        var recommendation = _meetingManager.GetRecommendationByPanelAndPanelPage(id);;
        if (recommendation == null)
        {
            return NotFound();
        }

        var model = new RecommendationViewModel
        {
            Id = recommendation.Id, Title = recommendation.Title, Description = recommendation.Description, 
            Period = recommendation.Period, PanelPageId = recommendation.PanelPage.Id, PanelId = recommendation.PanelPage.Panel.Id
        };

        return View(model);
    }

    [Authorize(Roles = "organization,admin")]
    [HttpPost]
    public IActionResult EditRecommendation(RecommendationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var recommendation = _meetingManager.GetRecommendationByPanelAndPanelPage(model.Id);
            if (recommendation == null)
            {
                return NotFound();
            }

            var panelPage = _meetingManager.GetPanelPage(model.PanelPageId);

            _meetingManager.UpdateRecommendation(
                model.Id,
                model.Title,
                model.Description,
                recommendation.Status,
                // recommendation.VoteOptions,
                panelPage,
                // model.SelectedVoteOptionType,
                model.Period,
                model.IsPublic
            );

            return RedirectToAction("Index", new { panelId = model.PanelId });
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [Authorize(Roles = "organization,admin")] 
    [HttpGet] 
    public IActionResult AddPost(long panelPageId)
    {
        ViewBag.PanelPageId = panelPageId;
        return View(new NewPostViewModel { PanelPageId = panelPageId });
    }

   [HttpPost]
    [Authorize(Roles = "organization")]
    public IActionResult AddPost(NewPostViewModel postModel)
    {
        if (!ModelState.IsValid)
            return View(postModel);
        _postManager.AddPost(postModel.PanelPageId, postModel.Title, postModel.Content, postModel.IsPublic);

        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPosts(postModel.PanelPageId);
        if (panelPage == null || panelPage.Panel == null)
        {
            return NotFound("Panel of PanelPage niet gevonden.");
        }
        return RedirectToAction("Index", new { panelId = panelPage.Panel.Id });
    }

    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult EditPost(long postId)
    {
        var post = _postManager.GetPost(postId);
        if (post == null)
        {
            return NotFound();
        }

        if (post.PanelPage == null || post.PanelPage.Panel == null)
        {
            _logger.LogError($"PanelPage or Panel not found for Post ID: {postId}");
            return NotFound("Gerelateerde panelinformatie niet gevonden.");
        }

        
        var editPostModel = new EditPostViewModel
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            IsPublic = post.IsPublic,
            PanelPageId = post.PanelPage.Id,
            PanelId = post.PanelPage.Panel.Id
        };

        return View(editPostModel);
    }
    
    [Authorize(Roles = "organization")]
    [HttpPost]
    public IActionResult EditPost(EditPostViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var post = _postManager.GetPost(model.Id);
        if (post == null)
        {
            return NotFound();
        }

        _postManager.UpdatePost(model.Id, model.Title, model.Content, model.IsPublic);

        return RedirectToAction("Index", new { panelId = post.PanelPage.Panel.Id });
    }
    
    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult DeletePost(long postId)
    {
        var post = _postManager.GetPost(postId);
        if (post == null)
        {
            return NotFound();
        }

        _postManager.RemovePost(post);

        return RedirectToAction("Index", new { panelId = post.PanelPage.Panel.Id });
    }
    
    [Authorize(Roles = "organization,panelmember")]
    [HttpPost]
    public async Task<IActionResult> Upload(List<IFormFile> files, long meetingId)
    {
        var combinedContent = new StringBuilder();
        var i = 0;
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
                i++;
                using var reader = new StreamReader(file.OpenReadStream());
                string content = await reader.ReadToEndAsync();
                
                //Turning files into strings for summarizing
                combinedContent.AppendLine($"--- Inhoud File {i} ---\n");
                combinedContent.AppendLine(content + "\n\n");
                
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
                    Path = "uploads/reports/" + fileName
                };
                meeting.Files.Add(uploadedFile);
            }
        }
        //DISABLE THE SUMMARIZE WHEN TESTING.
        //meeting.Summary = await _meetingManager.SummarizeTextFilesWithAi(combinedContent.ToString()); 
        _meetingManager.UpdateMeeting(meeting);
        var panel = _meetingManager.GetPanelFromMeeting(meetingId);
        return RedirectToAction("Index", new {panelId = panel.Id});
    }

    [Authorize (Roles = "organization, panelmember")]
    [HttpGet]
    public IActionResult Download(string filePath, string fileName)
    {
        var root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var fullPath = Path.Combine(root, filePath);

        if (!System.IO.File.Exists(fullPath))
            return NotFound();

        var fileBytes = System.IO.File.ReadAllBytes(fullPath);
        var contentType = "application/octet-stream";
        return File(fileBytes, contentType, fileName);
    }
    
    [Authorize(Roles = "organization, admin")]
    [HttpGet]
    public IActionResult AddTimeline(long panelPageId)
    {
        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(panelPageId);

        var recommendations = _meetingManager.GetUnassignedRecommendations(panelPageId);
        ViewBag.Recommendations = recommendations;

        var model = new TimelineViewModel
        {
            PanelPageId = panelPage.Id,
            Steps = new List<StepViewModel>()
        };
        return View(model);
    }
    
   [HttpPost]
[Authorize(Roles = "organization, admin")]
public async Task<IActionResult> AddTimeline(TimelineViewModel model)
{
    var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(model.PanelPageId);
    var timeline = _meetingManager.AddTimeline(model.PanelPageId, model.Title, new List<Step>());

    if (model.Steps == null || !model.Steps.Any())
    {
        ModelState.AddModelError("", "A timeline must have at least one step.");
        _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(model.PanelPageId);
        ViewBag.Recommendations = _meetingManager.GetUnassignedRecommendations(model.PanelPageId);
        return View(model);
    }
    
    foreach (var stepVm in model.Steps)
    {
        var period = new PeriodTimeline
        {
            StartDate = stepVm.Period?.StartDate,
            EndDate = stepVm.Period?.EndDate
        };

        var step = _meetingManager.AddStep(stepVm.Title, stepVm.Description, period, timeline);

        if (stepVm.Recommendations != null)
        {
            foreach (var recommendationId in stepVm.Recommendations)
            {
                _meetingManager.AddRecommendationToStep(step.Id, recommendationId);
            }
        }
        
        if (stepVm.UploadedFiles != null && stepVm.UploadedFiles.Count > 0)
        {
            foreach (var file in stepVm.UploadedFiles)
            {
                if (file.Length > 0)
                {
                    string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/stepfiles");
                    if (!Directory.Exists(uploadDir))
                        Directory.CreateDirectory(uploadDir);

                    string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadDir, fileName);

                    using var fileStream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(fileStream);

                    var uploadedFile = new File
                    {
                        Name = file.FileName,
                        Path = "uploads/stepfiles/" + fileName
                    };

                    _meetingManager.AddFileToStep(step.Id, uploadedFile);
                }
            }
        }
    }

    return RedirectToAction("Index", new { panelId = panelPage.Panel.Id });
}
    
    [HttpGet]
    public IActionResult StepRecommendation(long stepId)
    {
        var step = _meetingManager.GetStepWithRecommendations(stepId); 
        if (step == null)
            return NotFound();

        return View(step); 
    }

    [Authorize(Roles = "organization, admin")]
    [HttpGet]
    public IActionResult AddStepToTimeline(long timelineId)
    {
        var timeline = _meetingManager.GetTimelineWithSteps(timelineId);
        if (timeline == null) return NotFound();

        ViewBag.Recommendations = _meetingManager.GetUnassignedRecommendations(timeline.PanelPageId);
        var model = new StepViewModel
        {
            TimelineId = timelineId ,
        };
        return View(model);
    }

    [Authorize(Roles = "organization, admin")]
    [HttpPost]
    public IActionResult AddStepToTimeline(long timelineId, StepViewModel model)
    {
        var timeline = _meetingManager.GetTimelineWithSteps(timelineId);
        if (timeline == null) return NotFound();
        
        if (!ModelState.IsValid)
        {
            ViewBag.Recommendations = _meetingManager.GetUnassignedRecommendations(timeline.PanelPageId);
            return View(model);
        }

        var period = model.Period;
        var step = _meetingManager.AddStep(model.Title, model.Description, period, timeline);

        if (model.Recommendations != null)
        {
            foreach (var recId in model.Recommendations)
            {
                _meetingManager.AddRecommendationToStep(step.Id, recId);
            }
        }

        return RedirectToAction("Index", new { panelId = timeline.PanelPage.Panel.Id });
    }
    
    [Authorize(Roles = "organization, admin")]
    [HttpGet]
    public IActionResult EditTimeline(long timelineId)
    {
        var timeline = _meetingManager.GetTimelineWithSteps(timelineId);
        if (timeline == null)
            return NotFound();

        var model = new TimelineViewModel
        {
            Id = timeline.Id,
            PanelPageId = timeline.PanelPageId,
            Title = timeline.Title,
            Steps = timeline.Steps?.Select(s => new StepViewModel
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                Period = s.Period,
                Recommendations = s.Recommendations?.Select(r => r.Id).ToList() ?? new List<long>()
            }).ToList() ?? new List<StepViewModel>()
        };

        ViewBag.Recommendations = _meetingManager.GetUnassignedRecommendations(timeline.PanelPageId);

        return View(model);
    }

    [Authorize(Roles = "organization, admin")]
    [HttpPost]
    public async Task<IActionResult> EditTimeline(TimelineViewModel model, string deletedStepIds)
    {
        
        if (model.Steps == null || !model.Steps.Any())
        {
            ModelState.AddModelError("", "A timeline must have at least one step.");
            ViewBag.Recommendations = _meetingManager.GetUnassignedRecommendations(model.PanelPageId);
            return View(model);
        }
        
        if (!ModelState.IsValid)
        {
            ViewBag.Recommendations = _meetingManager.GetUnassignedRecommendations(model.PanelPageId);
            return View(model);
        }
        
        if (!string.IsNullOrEmpty(deletedStepIds))
        {
            var ids = deletedStepIds.Split(',').Select(long.Parse).ToList();
            foreach (var id in ids)
            {
                _meetingManager.DeleteStep(id);
            }
        }

        var updatedSteps = model.Steps.Select(s => new Step
        {
            Id = s.Id,
            Title = s.Title,
            Description = s.Description,
            Period = s.Period,
            Recommendations = s.Recommendations?.Select(rid => new Recommendation { Id = rid }).ToList()
        }).ToList();

        _meetingManager.UpdateTimeline(model.Id, model.Title, updatedSteps);

        for (int i = 0; i < model.Steps.Count; i++)
        {
            var stepVm = model.Steps[i];
            if (stepVm.UploadedFiles != null && stepVm.UploadedFiles.Count > 0)
            {
                foreach (var file in stepVm.UploadedFiles)
                {
                    if (file.Length > 0)
                    {
                        string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/stepfiles");
                        if (!Directory.Exists(uploadDir))
                            Directory.CreateDirectory(uploadDir);

                        string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                        string filePath = Path.Combine(uploadDir, fileName);

                        using var fileStream = new FileStream(filePath, FileMode.Create);
                        await file.CopyToAsync(fileStream);

                        var uploadedFile = new File
                        {
                            Name = file.FileName,
                            Path = "uploads/stepfiles/" + fileName
                        };

                        _meetingManager.AddFileToStep(stepVm.Id, uploadedFile);
                    }
                }
            }
        }

        return RedirectToAction("Index", new { panelId = model.PanelPageId });
    }
    
    [HttpGet]
    public IActionResult StepFiles(long stepId)
    {
        var step = _meetingManager.GetStepWithRecommendations(stepId);
        if (step == null || step.Files == null)
            return NotFound();
        return View(step.Files);
    }
}