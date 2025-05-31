using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.QuizManager;
using PanelApp.UI.Web.Models;
using PanelApp.UI.Web.Models.ViewModel.Suggestion.Quiz;

namespace PanelApp.UI.Web.Controllers.CitizenPanel;

[Authorize(Roles = "admin")]
public class AdminQuizController : Controller
{
    private readonly IQuizManager _quizManager;

    public AdminQuizController(IQuizManager quizManager)
    {
        _quizManager = quizManager;
    }

    public IActionResult Index(string searchTerm)
    {
        var quizzes = _quizManager.GetAllQuizzes();
    
        if (!string.IsNullOrEmpty(searchTerm))
        {
            quizzes = quizzes.Where(q => q.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }
    
        var viewModel = new QuizListModel
        {
            Quizzes = quizzes,
            SearchTerm = searchTerm,
            SuccessMessage = TempData["SuccessMessage"]?.ToString(),
            ErrorMessage = TempData["ErrorMessage"]?.ToString()
        };
        return View(viewModel);
    }

    [HttpGet]
    public IActionResult CreateQuestion(long quizId)
    {
        var viewModel = new QuestionAdminViewModel
        {
            QuizId = quizId
        };
        return View(viewModel);
    }

    [HttpPost]
    public IActionResult CreateQuestion(QuestionAdminViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {        
            var quiz = _quizManager.GetQuiz(model.QuizId);
            if (quiz == null)
            {
                ModelState.AddModelError("", "The specified quiz does not exist.");
                return View(model);
            }
            
            var question = new Question
            {
                Description = model.Description,
                QuizId = model.QuizId,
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
    public IActionResult EditQuestion(long id) // Changed parameter name from questionId to id
    {
        var question = _quizManager.GetQuestion(id); // Use id
        if (question == null)
        {
            return NotFound();
        }            
        
        var viewModel = new QuestionAdminViewModel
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
            var question = _quizManager.GetQuestion(model.Id);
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
    public IActionResult DeleteQuestion(long id) // Changed parameter name from candidateId to id
    {
        try
        {
            _quizManager.DeleteQuestion(id); // Use id
            TempData["SuccessMessage"] = "Question deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
    
    public IActionResult DeleteConfirmation(long id) // Changed parameter name from candidateId to id
    {
        var question = _quizManager.GetQuestion(id); // Use id
        if (question == null)
        {
            return NotFound();
        }
        return View(question);
    }
}