using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.quizManager;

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
}