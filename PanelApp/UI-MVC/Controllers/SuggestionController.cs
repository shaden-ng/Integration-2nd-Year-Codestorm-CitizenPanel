using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.suggestion;
using PanelApp.UI.Web.Models.Dto;
using PanelApp.BL.UserManager;
using PanelApp.BL.SuggestionManager;

namespace PanelApp.UI.Web.Controllers
{
    [Authorize(Roles = "admin")]
    public class SuggestionController : Controller
    {
        private readonly ISuggestionManager _suggestionManager;
        private readonly IUserManager _userManager;

        public SuggestionController(ISuggestionManager suggestionManager, IUserManager userManager)
        {
            _suggestionManager = suggestionManager;
            _userManager = userManager;
        }

        // GET: Suggestion
        public IActionResult Index()
        {
            var suggestions = _suggestionManager.GetAllSuggestions();
            var suggestionDtos = suggestions.Select(s => new SuggestionDto
            {
                Id = s.Id,
                Links = s.Links,
                SuggestedProcess = s.SuggestedProcess,
                SuggestedPolicy = s.SuggestedPolicy,
                MinAverageWeight = s.MinAverageWeight,
                Budget = s.Budget
            }).ToList();

            return View(suggestionDtos);
        }

        // GET: Suggestion/Create
        public IActionResult Create()
        {
            return View(new SuggestionDto());
        }

        // POST: Suggestion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SuggestionDto suggestionDto)
        {
            if (!ModelState.IsValid)
            {
                return View(suggestionDto);
            }

            try
            {
                var suggestion = new Suggestion
                {
                    Links = suggestionDto.Links,
                    SuggestedProcess = suggestionDto.SuggestedProcess,
                    SuggestedPolicy = suggestionDto.SuggestedPolicy,
                    MinAverageWeight = suggestionDto.MinAverageWeight,
                    Budget = suggestionDto.Budget,
                    Policies = new List<Policy>()
                };

                _suggestionManager.AddSuggestion(suggestion);
                TempData["SuccessMessage"] = "Suggestion created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An unexpected error occurred while saving the suggestion: {ex.Message}");
                return View(suggestionDto);
            }
        }
    }
}
