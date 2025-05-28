using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.QuizManager;
using PanelApp.UI.Web.Models;
using PanelApp.UI.Web.Models.Dto;
using PanelApp.UI.Web.Models.Dto.Suggestion.AnswerOption;
using PanelApp.UI.Web.Models.ViewModel.Suggestion.Quiz;

namespace PanelApp.UI.Web.Controllers.Suggestion;

public class QuizController : Controller
{
    private readonly IQuizManager _quizManager;

    public QuizController(IQuizManager quizManager)
    {
        _quizManager = quizManager;
    }

    public IActionResult Index()
    {
        // Get the quiz questions from the manager
        var quiz = _quizManager.GetQuiz(2);
        if (quiz == null)
        {
            return NotFound("Quiz not found.");
        }
        var questions = _quizManager.GetQuestionsByQuizId(quiz.Id);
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
            UserSelectedAmbitionLevel = suggestedAmbitionLevel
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
        
        viewModel.UserSelectedAmbitionLevel ??= viewModel.SuggestedAmbitionLevel;
        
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
            viewModel.UserSelectedAmbitionLevel = viewModel.SuggestedAmbitionLevel;
        }
        
        HttpContext.Session.SetString("QuizResult", JsonSerializer.Serialize(viewModel, new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve }));

        return View("ProcessVisualization", viewModel); // Ensure correct view name
    }
}