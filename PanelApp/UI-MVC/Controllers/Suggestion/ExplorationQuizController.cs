using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.ExplorationManager;
using PanelApp.BL.QuizManager;

namespace PanelApp.UI.Web.Controllers.Suggestion;
public class ExplorationQuizController : Controller
{
    private readonly IExplorationManager _explorationManager;
    private readonly IQuizManager _quizManager;

    public ExplorationQuizController(IExplorationManager explorationManager, IQuizManager quizManager)
    {
        _explorationManager = explorationManager;
        _quizManager = quizManager;
    }
    public IActionResult Index()
    {
        var allQuizzes = _quizManager.GetAllQuizzes();
        var explorationQuiz = allQuizzes.FirstOrDefault(q => q.Title == "Verkenning Burgerpanels");

        if (explorationQuiz == null)
        {
            return NotFound("Verkenning Burgerpanels quiz niet gevonden. Controleer of de DataSeeder correct is uitgevoerd.");
        }
        
        return View("Index", explorationQuiz);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(long quizId, Dictionary<long, string> questionAnswers)
    {
        if (questionAnswers == null || !questionAnswers.Any())
        {
            TempData["ErrorMessage"] = "Gelieve de vragen te beantwoorden.";
            return RedirectToAction(nameof(Index), new { quizId });
        }

        var userAnswers = questionAnswers.Select(qa => new UserAnswersInput
        {
            QuestionId = qa.Key,
            AnswerValue = qa.Value
        }).ToList();

        var suggestions = _explorationManager.EvaluateUserAnswers(quizId, userAnswers);
        ViewBag.QuizId = quizId;

        if (suggestions.All(s => !s.IsSuitable))
        {
            ViewBag.UnsuitabilityReason = "Geen geschikt beleidsmiddelen gevonden op basis van uw antwoorden.";
        }

        TempData["Suggestions"] = JsonSerializer.Serialize(suggestions);
        return RedirectToAction("Result", new { quizId });
    }
    
    [HttpGet]
    public IActionResult Result(int quizId)
    {
        // Retrieve suggestions from TempData
        var suggestionsJson = TempData["Suggestions"] as string;
        var suggestions = suggestionsJson != null 
            ? JsonSerializer.Deserialize<List<PolicySuggestion>>(suggestionsJson) 
            : new List<PolicySuggestion>();
    
        ViewBag.QuizId = quizId;
        return View(suggestions);
    }
}
