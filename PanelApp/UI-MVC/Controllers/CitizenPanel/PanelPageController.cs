using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Tokens;
using PanelApp.BL;
using PanelApp.BL.CloudStorageManager;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Util;
using PanelApp.BL.MeetingManager;
using PanelApp.BL.PanelManager;
using PanelApp.BL.PostManager;
using PanelApp.BL.SurveyManager;
using PanelApp.UI.Web.Models.ViewModel.CitizenPanel.PanelPage;
using PanelApp.UI.Web.Models.ViewModel.Meeting;
using File = PanelApp.BL.Domain.Meeting.File;

namespace PanelApp.UI.Web.Controllers.CitizenPanel;

public class PanelPageController : Controller
{
    private readonly IMeetingManager _meetingManager;
    private readonly IPanelManager _panelManager;
    private readonly IPostManager _postManager;
    private readonly ISurveyManager _surveyManager;
    private ILogger<PanelPageController> _logger;
    private readonly GeoDataService _geoDataService;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly ICloudStorageService _cloudStorageService;

    public PanelPageController(IMeetingManager meetingManager, IPanelManager panelManager, IPostManager postManager,
        ILogger<PanelPageController> logger, GeoDataService geoDataService, ISurveyManager surveyManager, IWebHostEnvironment webHostEnvironment,
        ICloudStorageService cloudStorageService)
    {
        _meetingManager = meetingManager;
        _panelManager = panelManager;
        _postManager = postManager;
        _logger = logger;
        _geoDataService = geoDataService;
        _surveyManager = surveyManager;
        _webHostEnvironment = webHostEnvironment;
        _cloudStorageService = cloudStorageService;
    }

    [HttpGet]
    public IActionResult Index(long panelId)
    {
        var panel = _panelManager.GetPanelWithPanelPage(panelId);
        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(panel.PanelPage.Id);

        var surveys = _surveyManager.GetSurveysByPanelId(panelId);
        ViewBag.Surveys = surveys;
        
        return View(panelPage);
    }

    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult AddPanelPage(long panelId)
    {
        var panel = _panelManager.GetPanelWithPanelPage(panelId);
        return View(new NewPanelPageViewModel
            { PanelId = panelId, PanelName = panel.Name, PanelDescription = panel.Description });
    }
    
    [HttpGet]
    public IActionResult PanelPage(long id)
    {
        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(id);
        return View(panelPage);
    }

    [Authorize(Roles="organization,admin")]
    [HttpGet]
    public IActionResult PanelMembers(long panelId)
    {
        var panel = _panelManager.GetPanelWithPanelCriteriaAndCharacteristicsAndReserveesWithCharacteristics(panelId);
        return View(panel);
    }
    
    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult AddRecommendation(long panelId)
    {
        var panel = _panelManager.GetPanelWithPanelPage(panelId);
        return View(new NewRecommendationViewModel
        { 
            PanelId = panelId, 
            PanelName = panel.Name, 
            PanelDescription = panel.Description,
            PanelPageId = panel.PanelPage.Id
        });
    }

    [Authorize(Roles = "organization")]
    [HttpPost]
    public IActionResult AddPanelPage(NewPanelPageViewModel panelPageViewModel)
    {
        if (!ModelState.IsValid)
        {
            var panel = _panelManager.GetPanelWithPanelPage(panelPageViewModel.PanelId);
            if (panel != null)
            {
                panelPageViewModel.PanelName = panel.Name;
                panelPageViewModel.PanelDescription = panel.Description;
            }
            return View(panelPageViewModel);
        }
        
        var createdPanelPage =
            _meetingManager.AddPanelPage(panelPageViewModel.PanelId, panelPageViewModel.Status);
        if (createdPanelPage == null)
        {
            ModelState.AddModelError("", "Er is een fout opgetreden bij het aanmaken van de panelpagina.");
        }
        return RedirectToAction("Index", "PanelPage", new { panelId = panelPageViewModel.PanelId });
    }
    
    [Authorize(Roles = "organization")]
    [HttpPost]
    public IActionResult AddRecommendation(NewRecommendationViewModel model)
    {
        if (!ModelState.IsValid) 
        {
            var panel = _panelManager.GetPanelWithPanelPage(model.PanelId);
            if (panel != null)
            {
                model.PanelName = panel.Name;
                model.PanelDescription = panel.Description;
            }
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

                var recommendation = _meetingManager.AddRecommendation(rec.Title, rec.Description, Status.OPEN, new List<VoteOption>(), panelPage,
                    rec.SelectedVoteOptionType,
                    period,
                    rec.IsPublic
                );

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

    [Authorize(Roles = "organization")]
    [HttpDelete]
    public IActionResult DeleteRecommendation(long id)
    {
        try
        {
            _meetingManager.RemoveRecommendation(id);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting recommendation");
            return StatusCode(500, "Er is een fout opgetreden bij het verwijderen van de aanbeveling.");
        }
    }
    
    [Authorize(Roles = "organization")]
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
            IsPublic = recommendation.IsPublic, IsExecuted = recommendation.IsExecuted, Explanation = recommendation.Explanation,
            Period = recommendation.Period, PanelPageId = recommendation.PanelPage.Id, PanelId = recommendation.PanelPage.Panel.Id
        };

        return View(model);
    }
    
    [Authorize(Roles = "organization")]
    [HttpPost]
    public IActionResult EditRecommendation(RecommendationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var recommendation = _meetingManager.GetRecommendation(model.Id);
            if (recommendation == null)
            {
                return NotFound();
            }

            var panelPage = _meetingManager.GetPanelPage(model.PanelPageId);

            _meetingManager.UpdateRecommendation(model.Id, model.Title, model.Description, model.Status,
                panelPage, model.Period, model.IsPublic, model.IsExecuted, model.Explanation
            );

            return RedirectToAction("Index", new { panelId = model.PanelId });
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }


    [Authorize(Roles = "organization,admin,panelmember")] 
    [HttpGet] 
    public IActionResult AddPost(long panelPageId)
    {
        ViewBag.Id = panelPageId;
        return View(new NewPostViewModel { PanelPageId = panelPageId });
    }

    [HttpPost]
    [Authorize(Roles = "organization,panelmember")]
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
            // PanelId = post.PanelPage.Panel.Id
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
    [HttpPost]
    public IActionResult DeletePost(long postId, long panelPageId)
    {
        var post = _postManager.GetPost(postId);
        if (post == null)
        {
            return NotFound();
        }
        
        _postManager.RemovePost(post);
        var panelPage = _meetingManager.GetPanelPage(panelPageId); 
        if (panelPage == null || panelPage.Panel == null)
        {
            return RedirectToAction("Index", "Home");
        }

        return RedirectToAction("Index", new { panelId = panelPage.Panel.Id });
    }
/*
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
    */

    [Authorize(Roles = "organization, panelmember")]
    [HttpGet]
    public IActionResult Download(string filePath, string fileName)
    {
        // Als het bestand in de cloud zit (GCS-link)
        if (filePath.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        {
            return Redirect(filePath); // browser download rechtstreeks van GCS
        }

        // Lokaal bestand
        var root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var fullPath = Path.Combine(root, filePath);

        if (!System.IO.File.Exists(fullPath))
            return NotFound();

        var fileBytes = System.IO.File.ReadAllBytes(fullPath);
        var contentType = "application/octet-stream";
        return File(fileBytes, contentType, fileName);
    }

    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult AddTimeline(long panelPageId)
    {
        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(panelPageId);

        var recommendations = _meetingManager.GetTimelineWithRecommendations(panelPageId);
        ViewBag.Recommendations = recommendations;

        var model = new TimelineViewModel
        {
            PanelPageId = panelPage.Id,
            Steps = new List<StepViewModel>()
        };
        return View(model);
    }
/*
    [HttpPost]
    [Authorize(Roles = "organization")]
    public async Task<IActionResult> AddTimeline(TimelineViewModel model)
    {
        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(model.PanelPageId);

        if (!ModelState.IsValid)
        {
            ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(model.PanelPageId);
            return View(model);
        }

        var timeline = _meetingManager.AddTimeline(model.PanelPageId, model.Title, new List<Step>());

        if (model.Steps == null || !model.Steps.Any())
        {
            ModelState.AddModelError("", "Een tijdlijn moet minstens één stap hebben.");
            ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(model.PanelPageId);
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
    */

    [HttpPost]
    [Authorize(Roles = "organization")]
    public async Task<IActionResult> AddTimeline(TimelineViewModel model)
    {
        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(model.PanelPageId); 
    
        if (!ModelState.IsValid)
        {
            ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(model.PanelPageId);
            return View(model);
        }
    
        var timeline = _meetingManager.AddTimeline(model.PanelPageId, model.Title, new List<Step>());

        if (model.Steps == null || !model.Steps.Any())
        {
            ModelState.AddModelError("", "Een tijdlijn moet minstens één stap hebben.");
            ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(model.PanelPageId);
            return View(model);
        }

        foreach (var stepVm in model.Steps)
        {
            var period = new PeriodTimeline
            {
                StartDate = model.Period?.StartDate.HasValue == true
                    ? DateTime.SpecifyKind(model.Period.StartDate.Value, DateTimeKind.Utc)
                    : null,
                EndDate = model.Period?.EndDate.HasValue == true
                    ? DateTime.SpecifyKind(model.Period.EndDate.Value, DateTimeKind.Utc)
                    : null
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
                        var folder = "uploads/stepfiles";
                        var filePath = await UploadFileAsync(file, folder);

                        var uploadedFile = new File
                        {
                            Name = file.FileName,
                            Path = filePath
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

    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult AddStepToTimeline(long timelineId)
    {
        var timeline = _meetingManager.GetTimelineWithSteps(timelineId);
        if (timeline == null) return NotFound();

        ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(timeline.PanelPageId);
        var model = new StepViewModel
        {
            TimelineId = timelineId ,
        };
        return View(model);
    }
/*
    [Authorize(Roles = "organization")]
    [HttpPost]
    public async Task<IActionResult> AddStepToTimeline(long timelineId, StepViewModel model)
    {
        var timeline = _meetingManager.GetTimelineWithSteps(timelineId);
        if (timeline == null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(timeline.PanelPageId);
            return View(model);
        }

        var period = new PeriodTimeline
        {
            StartDate = model.Period?.StartDate,
            EndDate = model.Period?.EndDate
        };

        var step = _meetingManager.AddStep(model.Title, model.Description, period, timeline);

        if (model.Recommendations != null)
        {
            foreach (var recommendationId in model.Recommendations)
            {
                _meetingManager.AddRecommendationToStep(step.Id, recommendationId);
            }
        }

        if (model.UploadedFiles != null && model.UploadedFiles.Count > 0)
        {
            foreach (var file in model.UploadedFiles)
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

        return RedirectToAction("Index", new { panelId = timeline.PanelPage.Panel.Id });
    }
    */
    [Authorize(Roles = "organization")]
    [HttpPost]
    public async Task<IActionResult> AddStepToTimeline(long timelineId, StepViewModel model)
    {
        var timeline = _meetingManager.GetTimelineWithSteps(timelineId);
        if (timeline == null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(timeline.PanelPageId);
            return View(model);
        }

        var period = new PeriodTimeline
        {
            StartDate = model.Period?.StartDate != null ? DateTime.SpecifyKind(model.Period.StartDate.Value, DateTimeKind.Utc) : null,
            EndDate = model.Period?.EndDate != null ? DateTime.SpecifyKind(model.Period.EndDate.Value, DateTimeKind.Utc) : null
        };

        var step = _meetingManager.AddStep(model.Title, model.Description, period, timeline);

        if (model.Recommendations != null)
        {
            foreach (var recommendationId in model.Recommendations)
            {
                _meetingManager.AddRecommendationToStep(step.Id, recommendationId);
            }
        }

        if (model.UploadedFiles != null && model.UploadedFiles.Count > 0)
        {
            foreach (var file in model.UploadedFiles)
            {
                if (file.Length > 0)
                {
                    var folder = "uploads/stepfiles";
                    var filePath = await UploadFileAsync(file, folder);

                    var uploadedFile = new File
                    {
                        Name = file.FileName,
                        Path = filePath
                    };

                    _meetingManager.AddFileToStep(step.Id, uploadedFile);
                }
            }
        }

        return RedirectToAction("Index", new { panelId = timeline.PanelPage.Panel.Id });
    }

    [Authorize(Roles = "organization")]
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

        ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(timeline.PanelPageId);

        return View(model);
    }
/*
    [Authorize(Roles = "organization")]
    [HttpPost]
    public async Task<IActionResult> EditTimeline(TimelineViewModel model, string deletedStepIds)
    {

        if (model.Steps == null || !model.Steps.Any())
        {
            ModelState.AddModelError("", "Een tijdlijn moet minstens één stap hebben.");
            ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(model.PanelPageId);
            return View(model);
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(model.PanelPageId);
            return View(model);
        }

        var timeline = _meetingManager.GetTimelineWithSteps(model.Id);
        int currentStepCount = timeline?.Steps?.Count ?? 0;

        if (!string.IsNullOrEmpty(deletedStepIds))
        {
            var idsToDelete = deletedStepIds.Split(',').Select(long.Parse).ToList();

            if (currentStepCount - idsToDelete.Count < 1)
            {
                ModelState.AddModelError("", "Er moet minstens één stap overblijven in de tijdlijn.");
                ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(model.PanelPageId);
                return View(model);
            }
            foreach (var id in idsToDelete)
            {
                _meetingManager.RemoveStep(id);
            }
        }

        var updatedSteps = model.Steps.Select(s => new Step
        {
            Id = s.Id,
            Title = s.Title,
            Description = s.Description,
            Period = s.Period,
            Recommendations = s.Recommendations?.Select(rid => new Recommendation { Id = rid }).ToList() ?? new List<Recommendation>()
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
    */
    [Authorize(Roles = "organization")]
    [HttpPost]
    public async Task<IActionResult> EditTimeline(TimelineViewModel model, string deletedStepIds)
    {
        if (model.Steps == null || !model.Steps.Any())
        {
            ModelState.AddModelError("", "Een tijdlijn moet minstens één stap hebben.");
            ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(model.PanelPageId);
            return View(model);
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(model.PanelPageId);
            return View(model);
        }

        var timeline = _meetingManager.GetTimelineWithSteps(model.Id);
        int currentStepCount = timeline?.Steps?.Count ?? 0;

        if (!string.IsNullOrEmpty(deletedStepIds))
        {
            var idsToDelete = deletedStepIds.Split(',').Select(long.Parse).ToList();

            if (currentStepCount - idsToDelete.Count < 1)
            {
                ModelState.AddModelError("", "Er moet minstens één stap overblijven in de tijdlijn.");
                ViewBag.Recommendations = _meetingManager.GetTimelineWithRecommendations(model.PanelPageId);
                return View(model);
            }

            foreach (var id in idsToDelete)
            {
                _meetingManager.RemoveStep(id);
            }
        }

        var updatedSteps = model.Steps.Select(s => new Step
        {
            Id = s.Id,
            Title = s.Title,
            Description = s.Description,
            Period = s.Period,
            Recommendations = s.Recommendations?.Select(rid => new Recommendation { Id = rid }).ToList() ?? new List<Recommendation>()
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
                        var folder = "uploads/stepfiles";
                        var filePath = await UploadFileAsync(file, folder);

                        var uploadedFile = new File
                        {
                            Name = file.FileName,
                            Path = filePath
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

    [HttpGet]
    public IActionResult GetFiles([FromQuery] long meetingId)
    {
        Meeting meeting = _meetingManager.GetMeetingWithFiles(meetingId);
        return PartialView("Partials/Files",meeting);
    }

    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult AddPanelPageContent(long panelPageId)
    {
        var panelPage = _meetingManager.GetPanelPageWithContents(panelPageId);
        if (panelPage == null) return NotFound();

        var model = new AddPanelPageContentViewModel
        {
            PanelPageId = panelPage.Id,
            Contents = panelPage.Contents.Select(c => new ContentViewModel
            {
                Id = c.Id,
                Type = c.Type,
                Data = c.Value,
            }).ToList()
        };

        return View(model);
    }

    [Authorize(Roles = "organization")]
    [HttpPost]
    [RequestSizeLimit(104857600)] // 100 MB
    public async Task<IActionResult> AddPanelPageContent(AddPanelPageContentViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var panelPage = _meetingManager.GetPanelPageWithContents(model.PanelPageId);
        if (panelPage == null) return NotFound();
        
        foreach (var contentItem in model.Contents)
        {
            if (contentItem.Type == InformationType.TEXT && !string.IsNullOrEmpty(contentItem.Data))
            {
                _meetingManager.AddContentToPanelPage(panelPage.Id, contentItem.Type, contentItem.Data, contentItem.Visibility);
            }
            else if ((contentItem.Type == InformationType.IMAGE ||
                      contentItem.Type == InformationType.VIDEO ||
                      contentItem.Type == InformationType.DOCUMENT)
                     && contentItem.File != null && contentItem.File.Length > 0)
            {
                var folder = contentItem.Type switch
                {
                    InformationType.IMAGE => "uploads/panelpage/images",
                    InformationType.VIDEO => "uploads/panelpage/videos",
                    InformationType.DOCUMENT => "uploads/panelpage/documents",
                    _ => throw new ArgumentOutOfRangeException()
                };

                var path = await UploadFileAsync(contentItem.File, folder);
                _meetingManager.AddContentToPanelPage(panelPage.Id, contentItem.Type, path, contentItem.Visibility);
            }
        }

        return RedirectToAction("Index", new { panelId = panelPage.Id });
    }

    private async Task<string> UploadFileAsync(IFormFile file, string folder)
    {
        if (file == null || file.Length == 0)
            return null;

        var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

        if (isDevelopment)
        {
            var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, folder);
            if (!Directory.Exists(uploadDir))
                Directory.CreateDirectory(uploadDir);

            var filePath = Path.Combine(uploadDir, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/{folder}/{fileName}"; 
        }
        else
        {
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            var contentType = file.ContentType;
            var objectKey = await _cloudStorageService.UploadFileAsync(memoryStream, fileName, contentType);

            return _cloudStorageService.GetFileUrl(objectKey);
        }
    }

    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult EditPanelPageContent(long panelPageId)
    {
        var panelPage = _meetingManager.GetPanelPageWithContents(panelPageId);
        if (panelPage == null) return NotFound();

        var model = new AddPanelPageContentViewModel
        {
            PanelPageId = panelPage.Id,
            Contents = panelPage.Contents.Select(c => new ContentViewModel
            {
                Id = c.Id,
                Type = c.Type,
                Data = c.Value
            }).ToList()
        };

        return View(model);
    }

    [Authorize(Roles = "organization")]
    [HttpPost]
    public async Task<IActionResult> EditPanelPageContent(AddPanelPageContentViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var panelPage = _meetingManager.GetPanelPageWithContents(model.PanelPageId);
        if (panelPage == null) return NotFound();

        foreach (var contentItem in model.Contents)
        {
            var existingContent = panelPage.Contents.FirstOrDefault(c => c.Id == contentItem.Id);
            if (existingContent == null) continue;
            existingContent.Visibility = contentItem.Visibility;
            
            if (contentItem.IsDeleted)
            {
                panelPage.Contents.Remove(existingContent);
                continue;
            }

            existingContent.Visibility = contentItem.Visibility;

            if (contentItem.Type == InformationType.TEXT && !string.IsNullOrEmpty(contentItem.Data))
            {
                existingContent.Type = contentItem.Type;
                existingContent.Value = contentItem.Data;
            }
            else if ((contentItem.Type == InformationType.IMAGE ||
                      contentItem.Type == InformationType.VIDEO ||
                      contentItem.Type == InformationType.DOCUMENT) 
                     && contentItem.File != null && contentItem.File.Length > 0)
            {
                var folder = contentItem.Type switch
                {
                    InformationType.IMAGE => "uploads/panelpage/images",
                    InformationType.VIDEO => "uploads/panelpage/videos",
                    InformationType.DOCUMENT => "uploads/panelpage/documents",
                    _ => throw new ArgumentOutOfRangeException()
                };

                var path = await UploadFileAsync(contentItem.File, folder);
                existingContent.Type = contentItem.Type;
                existingContent.Value = path;
            }
        }

        _meetingManager.UpdatePanelPage(panelPage);
        return RedirectToAction("Index", new { panelId = panelPage.Id });
    }

    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult AddProgressPost(long panelPageId)
    {
        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(panelPageId);
    
        var model = new ProgressPostViewModel
        {
            PanelPageId = panelPageId,
            Recommendations = panelPage.Recommendations?
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Title
                }).ToList() ?? new List<SelectListItem>()
        };
    
        return View(model);
    }

    [Authorize(Roles = "organization")]
    [HttpPost]
    public IActionResult AddProgressPost(ProgressPostViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(model.PanelPageId);
            model.Recommendations = panelPage.Recommendations?
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Title
                }).ToList() ?? new List<SelectListItem>();
            
            return View(model);
        }

        var recommendation = model.SelectedRecommendationId.HasValue 
            ? _meetingManager.GetRecommendation(model.SelectedRecommendationId.Value)
            : null;

        var post = new ProgressPost
        {
            Title = model.Title,
            Content = model.Content,
            PanelPage = _meetingManager.GetPanelPage(model.PanelPageId),
            Recommendation = recommendation,
            ShowChart = model.ShowChart,
            IsPublic = true,
            CreatedAt = DateTime.UtcNow
        };
        
        _postManager.AddProgressPost(post);

        var panelPages = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPosts(model.PanelPageId);
        return RedirectToAction("Index", new { panelId = panelPages.Panel.Id });
    }
    
    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult EditProgressPost(long progressPostId)
    {
        var post = _postManager.GetProgressPost(progressPostId);
        if (post == null)
        {
            return NotFound();
        }

        var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(post.PanelPageId);

        var model = new ProgressPostViewModel
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            SelectedRecommendationId = post.Recommendation?.Id,
            ShowChart = post.ShowChart,
            PanelPageId = post.PanelPageId,
            Recommendations = panelPage.Recommendations?
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Title
                }).ToList() ?? new List<SelectListItem>()
        };

        return View(model);
    }
    
    [Authorize(Roles = "organization")]
    [HttpPost]
    public IActionResult EditProgressPost(ProgressPostViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var panelPage = _meetingManager.GetPanelPageWithRecommendationAndVotesAndPanelAndMeetingsAndFilesAndPosts(model.PanelPageId);
            model.Recommendations = panelPage.Recommendations?
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Title
                }).ToList() ?? new List<SelectListItem>();
            return View(model);
        }

        var recommendation = model.SelectedRecommendationId.HasValue
            ? _meetingManager.GetRecommendation(model.SelectedRecommendationId.Value)
            : null;

        _postManager.UpdateProgressPost(
            model.Id,
            model.Title,
            model.Content,
            recommendation,
            model.ShowChart
        );

        return RedirectToAction("Index", new { panelId = model.PanelPageId });
    }
    
    [Authorize(Roles = "organization")]
    [HttpPost]
    public IActionResult DeleteProgressPost(long id)
    {
        var post = _postManager.GetProgressPost(id);
        if (post == null) return NotFound();

        var panelPageId = post.PanelPageId;

        _postManager.RemoveProgressPost(post);

        return RedirectToAction("Index", new { panelId = panelPageId });
    }

    [Authorize(Roles="organization,admin")]
    [HttpGet]
    public IActionResult GetCandidatePartial(long panelId)
    {
        var panel = _panelManager.GetPanelWithReserveesAndMembersWithCharacteristics(panelId);
        if (!panel.Members.IsNullOrEmpty())
        {
            var memberCandidates = new List<Candidate>();
            foreach (var member in panel.Members)
            {
                memberCandidates.Add(member.Candidate);
            }
            return PartialView("Partials/CandidateInfo", memberCandidates);
        }
        return PartialView("Partials/CandidateInfo", panel.ReserveesList);
    }
    
    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult AddMeeting(long panelPageId)
    {
        var panel = _meetingManager.GetPanelPageWithMeeting(panelPageId);
    
        if (panel == null)
        {
            return NotFound();
        }

        return View("AddMeeting", panel);
    }
    
    [Authorize(Roles = "organization")]
    [HttpPost]
    public IActionResult AddMeeting(NewMeetingViewModel model)
    {
        var panelPage = _meetingManager.GetPanelPageWithMeeting(model.Id);
        
        if (panelPage == null)
        {
            return NotFound();
        }

        _meetingManager.AddMeeting(panelPage.Id, model.Title, model.Description); 

        return RedirectToAction("Index", new { panelId = panelPage.Id });
    }
}
