using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        int total = model.SelectedAnswers.Sum();
        Console.Out.WriteLine(total);
        return null;
        //return View("PanelSuggestion");
    }
}