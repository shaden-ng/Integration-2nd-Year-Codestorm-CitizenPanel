using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;
using PanelApp.BL.QuizManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

[Authorize(Roles = "admin")]
public class AdminQuizController : Controller
{
    private readonly IQuizManager _quizManager;

    public AdminQuizController(IQuizManager quizManager)
    {
        _quizManager = quizManager;
    }

    public IActionResult Index()
    {
        var questions = _quizManager.GetAllQuestions();
        var viewModel = new QuestionListViewModel
        {
            Questions = questions,
            SuccessMessage = TempData["SuccessMessage"]?.ToString(),
            ErrorMessage = TempData["ErrorMessage"]?.ToString()
        };
        return View(viewModel);
    }

    [HttpGet]
    public IActionResult CreateQuestion()
    {
        return View(new QuestionAdminViewModel());
    }

    [HttpPost]
    public IActionResult CreateQuestion(QuestionAdminViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {            var question = new Question
            {
                Description = model.Description,
                Options = model.Options.Select(o => new AnswerOption
                {
                    Description = o.Description,
                    Weight = o.Weight
                }).ToList()
            };

            _quizManager.CreateQuestion(question);
            TempData["SuccessMessage"] = "Question created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult EditQuestion(long candidateId)
    {
        var question = _quizManager.GetQuestionById(candidateId);
        if (question == null)
        {
            return NotFound();
        }            var viewModel = new QuestionAdminViewModel
            {
                Id = question.Id,
                Description = question.Description,
                Options = question.Options.Select(o => new AnswerOptionViewModel
                {
                    Id = o.Id,
                    Description = o.Description,
                    Weight = o.Weight
                }).ToList()
            };

        return View(viewModel);
    }

    [HttpPost]
    public IActionResult EditQuestion(QuestionAdminViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var question = _quizManager.GetQuestionById(model.Id);
            if (question == null)
            {
                return NotFound();
            }            // Update the existing question's properties
            question.Description = model.Description;

            // Handle answer options
            var existingOptionIds = question.Options.Select(o => o.Id).ToList();
            var updatedOptionIds = model.Options.Where(o => o.Id != 0).Select(o => o.Id).ToList();

            // Remove options that are no longer present
            var optionsToRemove = question.Options.Where(o => !updatedOptionIds.Contains(o.Id)).ToList();
            foreach (var option in optionsToRemove)
            {
                question.Options.Remove(option);
            }

            // Update existing options and add new ones
            foreach (var optionModel in model.Options)
            {
                if (optionModel.Id != 0)
                {
                    // Update existing option
                    var existingOption = question.Options.FirstOrDefault(o => o.Id == optionModel.Id);
                    if (existingOption != null)
                    {
                        existingOption.Description = optionModel.Description;
                        existingOption.Weight = optionModel.Weight;
                    }
                }
                else
                {
                    // Add new option
                    question.Options.Add(new AnswerOption
                    {
                        Description = optionModel.Description,
                        Weight = optionModel.Weight
                    });
                }
            }

            _quizManager.UpdateQuestion(question);
            TempData["SuccessMessage"] = "Question updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteQuestion(long candidateId)
    {
        try
        {
            _quizManager.DeleteQuestion(candidateId);
            TempData["SuccessMessage"] = "Question deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
    
    public IActionResult DeleteConfirmation(long candidateId)
    {
        var question = _quizManager.GetQuestionById(candidateId);
        if (question == null)
        {
            return NotFound();
        }
        return View(question);
    }
}