using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.quizManager;
using PanelApp.UI.Web.Models.Dto;

namespace PanelApp.UI.Web.Controllers;

public class QuizController : Controller
{
    private readonly IQuizManager _quizManager;
    public QuizController(IQuizManager quizManager)
    {
        _quizManager = quizManager;
    }

    public IActionResult PanelQuiz()
    {
        var panelQuiz = _quizManager.GetQuizWithQuestionsAndAnswers(1);
        return View(panelQuiz);
    }

    [HttpPost]
    public IActionResult SubmitQuiz(QuizSubmissionViewModel model)
    {
        int total = model.AnswerScores.Sum();
        var suggestion = new Suggestion();
        if (total > 5)
        {
            suggestion = _quizManager.GetSuggestion(1);
        }
        else
        {
            suggestion = _quizManager.GetSuggestion(2);
        }
        return View("PanelSuggestion", suggestion);
    }
}