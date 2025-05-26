using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.PanelManager;
using PanelApp.BL.SurveyManager;
using PanelApp.BL.UserManager;
using PanelApp.UI.Web.Models.ViewModels;

namespace PanelApp.UI.Web.Controllers;

[Authorize(Roles = "organization")]
public class SurveyController : Controller
{    private readonly ISurveyManager _surveyManager;
    private readonly IPanelManager _panelManager;
    private readonly IUserManager _userManager;
    private readonly ILogger<SurveyController> _logger;

    public SurveyController(
        ISurveyManager surveyManager,
        IPanelManager panelManager,
        IUserManager userManager,
        ILogger<SurveyController> logger)
    {
        _surveyManager = surveyManager;
        _panelManager = panelManager;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index(long panelId)
    {
        var surveys = _surveyManager.GetSurveysByPanelId(panelId);
        var panel = _panelManager.GetPanel(panelId);
        
        var model = new SurveyListViewModel
        {
            Surveys = surveys,
            PanelId = panelId,
            PanelName = panel.Name
        };
        
        return View(model);
    }

    [HttpGet]
    public IActionResult Create(long panelId)
    {
        var panel = _panelManager.GetPanel(panelId);
        
        var model = new CreateSurveyViewModel
        {
            PanelId = panelId,
            PanelName = panel.Name
        };
        
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSurveyViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var survey = await _surveyManager.CreateSurveyAsync(model.PanelId, model.Title, model.Description);
            
            _logger.LogInformation($"Created survey with ID {survey.Id} for panel {model.PanelId}");
            
            return RedirectToAction("Details", new { id = survey.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error creating survey for panel {model.PanelId}");
            ModelState.AddModelError("", "An error occurred while creating the survey. Please try again.");
            return View(model);
        }
    }    [HttpGet]
    public IActionResult Details(long id)
    {
        var survey = _surveyManager.GetSurveyById(id);
        if (survey == null)
        {
            return NotFound();
        }

        // Add null checks to prevent NullReferenceException
        var model = new SurveyDetailsViewModel
        {
            Id = survey.Id,
            Title = survey.Title,
            Description = survey.Description,
            GoogleFormUrl = survey.GoogleFormUrl,
            GoogleFormEditUrl = survey.GoogleFormEditUrl,
            PanelId = survey.Panel?.Id ?? 0,
            PanelName = survey.Panel?.Name ?? "Unknown Panel",
            OrganizationName = survey.Organization?.Username ?? "Unknown Organization",
            IsCompleted = survey.IsCompleted
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Responses(long id)
    {
        var survey = _surveyManager.GetSurveyById(id);
        if (survey == null)
        {
            return NotFound();
        }

        try
        {
            var responses = await _surveyManager.GetSurveyResponses(id);
            
            var model = new SurveyResponsesViewModel
            {
                Id = survey.Id,
                Title = survey.Title,
                Description = survey.Description,
                PanelId = survey.Panel.Id,
                PanelName = survey.Panel.Name,
                Responses = responses
            };
            
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting responses for survey {id}");
            return RedirectToAction("Details", new { id });
        }
    }
    
    [HttpGet]
    public IActionResult ViewGoogleForm(long id)
    {
        var url = _surveyManager.GetGoogleFormUrl(id);
        return Redirect(url);
    }
    
    [HttpGet]
    public IActionResult EditGoogleForm(long id)
    {
        var url = _surveyManager.GetGoogleFormEditUrl(id);
        return Redirect(url);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ShareSurvey(long surveyId, long panelId)
    {
        try
        {
            await _surveyManager.ShareSurveyWithPanelMembersAsync(surveyId);
            TempData["SuccessMessage"] = "Enquête succesvol gedeeld met panelleden.";
            _logger.LogInformation($"Survey {surveyId} shared with panel members.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sharing survey {surveyId}.");
            TempData["ErrorMessage"] = "Er is een fout opgetreden bij het delen van de enquête.";
        }
        return RedirectToAction("Details", new { id = surveyId });
    }

    [HttpGet]
    [Authorize(Roles = "panelmember")]
    public async Task<IActionResult> PanelMemberSurveys(long panelId)
    {
        try
        {
            var surveys = _surveyManager.GetSurveysByPanelId(panelId);
            
            // Get the current panel member's email from claims
            var userEmail = User.Identity?.Name;
            if (string.IsNullOrEmpty(userEmail))
            {
                return NotFound("User email not found");
            }
            
            // Get the panel member by email
            var panelMember = _userManager.GetPanelMemberByEmail(userEmail);
            if (panelMember == null)
            {
                return NotFound("Panel member not found");
            }
            
            // Check which surveys the panel member has completed
            var completedSurveys = new List<long>();
            foreach (var survey in surveys)
            {
                var hasCompleted = await _surveyManager.HasPanelMemberCompletedSurvey(survey.Id, panelMember.Id);
                if (hasCompleted)
                {
                    completedSurveys.Add(survey.Id);
                }
            }
            
            ViewBag.CompletedSurveys = completedSurveys;
            
            return View(surveys.ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error retrieving surveys for panel member");
            return RedirectToAction("Index", "PanelPage", new { panelId });
        }
    }

    [HttpPost]
    [Authorize(Roles = "panelmember")]
    public async Task<IActionResult> MarkAsCompleted(long surveyId, long panelId)
    {
        try
        {
            // Get the current panel member's email from claims
            var userEmail = User.Identity?.Name;
            if (string.IsNullOrEmpty(userEmail))
            {
                return NotFound("User email not found");
            }
            
            // Get the panel member by email
            var panelMember = _userManager.GetPanelMemberByEmail(userEmail);
            if (panelMember == null)
            {
                return NotFound("Panel member not found");
            }
            
            // Mark the survey as completed by the panel member
            var success = await _surveyManager.MarkSurveyAsCompletedByPanelMember(surveyId, panelMember.Id);
            
            if (success)
            {
                _logger.LogInformation($"Panel member {panelMember.Id} marked survey {surveyId} as completed");
                TempData["SuccessMessage"] = "Survey marked as completed successfully.";
            }
            else
            {
                _logger.LogWarning($"Failed to mark survey {surveyId} as completed by panel member {panelMember.Id}");
                TempData["ErrorMessage"] = "Failed to mark survey as completed.";
            }
            
            return RedirectToAction("PanelMemberSurveys", new { panelId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error marking survey {surveyId} as completed");
            TempData["ErrorMessage"] = "An error occurred while marking the survey as completed.";
            return RedirectToAction("PanelMemberSurveys", new { panelId });
        }
    }
    
    [HttpPost]
    [Authorize(Roles = "organization")]
    public IActionResult UpdateSurveyStatus(long surveyId, bool isCompleted)
    {
        try
        {
            var survey = _surveyManager.UpdateSurveyCompletionStatus(surveyId, isCompleted);
            
            _logger.LogInformation($"Updated survey {surveyId} completion status to {isCompleted}");
            TempData["SuccessMessage"] = $"Survey {(isCompleted ? "marked as completed" : "marked as in progress")}.";
            
            return RedirectToAction("Details", new { id = surveyId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating survey {surveyId} completion status");
            TempData["ErrorMessage"] = "An error occurred while updating the survey status.";
            return RedirectToAction("Details", new { id = surveyId });
        }
    }
}
