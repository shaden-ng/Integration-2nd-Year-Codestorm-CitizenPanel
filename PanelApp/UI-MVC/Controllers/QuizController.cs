using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.QuizManager;
using PanelApp.UI.Web.Models;
using PanelApp.UI.Web.Models.Dto;

namespace PanelApp.UI.Web.Controllers;

public class QuizController : Controller
{
    private readonly IQuizManager _quizManager;

    public QuizController(IQuizManager quizManager)
    {
        _quizManager = quizManager;
    }

    public IActionResult Index()
    {
        var questions = _quizManager.GetAllQuestions();
        return View(questions);
    }

    [HttpPost]
    public IActionResult SubmitAnswers([FromBody] SubmitAnswersDto dto)
    {
        if (dto?.AnswerIds == null || !dto.AnswerIds.Any())
        {
            return BadRequest("Invalid or missing AnswerIds.");
        }

        var answerIds = dto.AnswerIds.Values.ToList();
        var answers = _quizManager.GetAnswerOptions(answerIds);
        
        // Calculate total score from weights
        int totalScore = answers.Sum(a => a.Weight);

        // Get suggested ambition level based on score
        var suggestedAmbitionLevel = _quizManager.GetSuggestedAmbitionLevel(totalScore);
        // Get all ambition levels for display/selection
        var allAmbitionLevels = _quizManager.GetAllAmbitionLevelsWithDetails();

        var viewModel = new QuizResultViewModel
        {
            Answers = answers,
            TotalScore = totalScore,
            SuggestedAmbitionLevel = suggestedAmbitionLevel,
            AllAmbitionLevels = allAmbitionLevels,
            UserSelectedAmbitionLevel = suggestedAmbitionLevel // Initially, user selected is the suggested one
        };

        HttpContext.Session.SetString("QuizResult", JsonSerializer.Serialize(viewModel, new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve }));
        return Ok(new { redirectUrl = Url.Action("Result") });
    }

    public IActionResult Result()
    {
        var viewModelJson = HttpContext.Session.GetString("QuizResult");
        if (string.IsNullOrEmpty(viewModelJson))
        {
            // Redirect to quiz start if no session data
            return RedirectToAction("Index");
        }

        var viewModel = JsonSerializer.Deserialize<QuizResultViewModel>(viewModelJson, new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve });
        
        if (viewModel == null || viewModel.SuggestedAmbitionLevel == null || viewModel.Answers == null)
        {
            return BadRequest("Invalid result data in session.");
        }
        
        // Ensure UserSelectedAmbitionLevel is set, default to suggested if null (e.g. first load)
        viewModel.UserSelectedAmbitionLevel ??= viewModel.SuggestedAmbitionLevel;

        // Re-serialize to session if we made changes (like setting UserSelectedAmbitionLevel)
        HttpContext.Session.SetString("QuizResult", JsonSerializer.Serialize(viewModel, new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve }));

        return View(viewModel);
    }

    [HttpGet] 
    public IActionResult ProcessVisualization(int? selectedAmbitionLevelId)
    {
        var viewModelJson = HttpContext.Session.GetString("QuizResult");
        if (string.IsNullOrEmpty(viewModelJson))
        {
            return RedirectToAction("Index"); 
        }

        var viewModel = JsonSerializer.Deserialize<QuizResultViewModel>(viewModelJson, new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve });
        if (viewModel == null || viewModel.SuggestedAmbitionLevel == null || viewModel.AllAmbitionLevels == null)
        {
            return BadRequest("Invalid result data for process visualization.");
        }

        if (selectedAmbitionLevelId.HasValue)
        {
            viewModel.UserSelectedAmbitionLevel = viewModel.AllAmbitionLevels.FirstOrDefault(al => al.Id == selectedAmbitionLevelId.Value) ?? viewModel.SuggestedAmbitionLevel;
        }
        else
        {
            // If no ID is passed, default to showing the initially suggested ambition level
            viewModel.UserSelectedAmbitionLevel = viewModel.SuggestedAmbitionLevel;
        }
        
        HttpContext.Session.SetString("QuizResult", JsonSerializer.Serialize(viewModel, new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve }));

        return View("ProcessVisualization", viewModel); // Ensure correct view name
    }
}