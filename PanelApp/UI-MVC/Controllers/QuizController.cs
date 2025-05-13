using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.util;
using PanelApp.BL.QuizManager;
using PanelApp.UI_MVC.Models;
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
        var avgWeight = answers.Average(a => a.Weight);
        var suggestion = _quizManager.GetSuggestionByMinAverageWeight(avgWeight);

        var viewModel = new QuizResultViewModel
        {
            Suggestion = suggestion,
            Answers = answers
        };

        HttpContext.Session.SetString("QuizResult", JsonSerializer.Serialize(viewModel));
        return Ok(new { redirectUrl = Url.Action("Result") });
    }


    public IActionResult Result()
    {
        var viewModelJson = HttpContext.Session.GetString("QuizResult");
        if (string.IsNullOrEmpty(viewModelJson))
        {
            return BadRequest("Invalid result data.");
        }

        var viewModel = System.Text.Json.JsonSerializer.Deserialize<QuizResultViewModel>(viewModelJson);
        if (viewModel == null || viewModel.Suggestion == null || viewModel.Answers == null)
        {
            return BadRequest("Invalid result data.");
        }

        return View(viewModel);
    }
}