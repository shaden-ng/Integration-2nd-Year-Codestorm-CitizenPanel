using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanelApp.BL.Domain.suggestion;
using PanelApp.UI.Web.Models.Dto;
using PanelApp.BL.UserManager;
using PanelApp.BL.SuggestionManager;
using PanelApp.BL.PolicyManager;

namespace PanelApp.UI.Web.Controllers
{
    [Authorize(Roles = "admin")]
    public class SuggestionController : Controller
    {
        private readonly ISuggestionManager _suggestionManager;
        private readonly IUserManager _userManager;
        private readonly IPolicyManager _policyManager;

        public SuggestionController(ISuggestionManager suggestionManager, IUserManager userManager, IPolicyManager policyManager)
        {
            _suggestionManager = suggestionManager;
            _userManager = userManager;
            _policyManager = policyManager;
        }        // GET: Suggestion
        public IActionResult Index()
        {
            var suggestions = _suggestionManager.GetAllSuggestions();
            
            var suggestionDtos = suggestions.Select(s => new SuggestionDto
            {
                Id = s.Id,
                SuggestedProcess = s.SuggestedProcess,
                SuggestedPolicy = s.SuggestedPolicy,
                MinAverageWeight = s.MinAverageWeight,
                Budget = s.Budget,
                HasQuizAssociation = s.Quiz != null
            }).ToList();

            return View(suggestionDtos);
        }        
        public IActionResult Create()
        {
            var policies = _policyManager.GetAllPolicies();
            ViewBag.Policies = new SelectList(policies, "Id", "Name");
            
            return View(new SuggestionDto());
        }     
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SuggestionDto suggestionDto)
        {
            // Get policies for dropdown in case we need to return to the view
            var policies = _policyManager.GetAllPolicies();
            ViewBag.Policies = new SelectList(policies, "Id", "Name", suggestionDto.SelectedPolicyId);

            if (!ModelState.IsValid)
            {
                return View(suggestionDto);
            }

            try
            {
                // If policy was selected from existing ones, get its name
                if (suggestionDto.SelectedPolicyId.HasValue)
                {
                    var selectedPolicy = _policyManager.GetPolicyById(suggestionDto.SelectedPolicyId.Value);
                    if (selectedPolicy != null)
                    {
                        suggestionDto.SuggestedPolicy = selectedPolicy.Name;
                    }
                }

                var suggestion = new Suggestion
                {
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
        }        // GET: Suggestion/Details/5
        public IActionResult Details(long id)
        {
            var suggestion = _suggestionManager.GetSuggestionById(id);
            if (suggestion == null)
            {
                return NotFound();
            }

            // Get policies related to this suggestion
            var policies = _policyManager.GetPoliciesBySuggestionId(id);            var suggestionDto = new SuggestionDto
            {
                Id = suggestion.Id,
                SuggestedProcess = suggestion.SuggestedProcess,
                SuggestedPolicy = suggestion.SuggestedPolicy,
                MinAverageWeight = suggestion.MinAverageWeight,
                Budget = suggestion.Budget,
                Policies = policies.Select(p => new PolicyDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    ModifiedAt = p.ModifiedAt,
                    SuggestionId = p.SuggestionId
                }).ToList(),
                HasQuizAssociation = suggestion.Quiz != null,
                QuizInfo = suggestion.Quiz != null ? $"Quiz ID: {suggestion.Quiz.Id}" : "No quiz associated"
            };

            return View(suggestionDto);
        }

        // GET: Suggestion/Edit/5
        public IActionResult Edit(long id)
        {
            var suggestion = _suggestionManager.GetSuggestionById(id);
            if (suggestion == null)
            {
                return NotFound();
            }

            // Get all policies for dropdown
            var policies = _policyManager.GetAllPolicies();
            ViewBag.Policies = new SelectList(policies, "Id", "Name");

            var suggestionDto = new SuggestionDto
            {
                Id = suggestion.Id,
                SuggestedProcess = suggestion.SuggestedProcess,
                SuggestedPolicy = suggestion.SuggestedPolicy,
                MinAverageWeight = suggestion.MinAverageWeight,
                Budget = suggestion.Budget
            };

            return View(suggestionDto);
        }

        // POST: Suggestion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(long id, SuggestionDto suggestionDto)
        {
            if (id != suggestionDto.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                // Get all policies for dropdown
                var policies = _policyManager.GetAllPolicies();
                ViewBag.Policies = new SelectList(policies, "Id", "Name", suggestionDto.SelectedPolicyId);
                return View(suggestionDto);
            }

            try
            {
                var suggestion = _suggestionManager.GetSuggestionById(id);
                if (suggestion == null)
                {
                    return NotFound();
                }

                // If policy was selected from existing ones, get its name
                if (suggestionDto.SelectedPolicyId.HasValue)
                {
                    var selectedPolicy = _policyManager.GetPolicyById(suggestionDto.SelectedPolicyId.Value);
                    if (selectedPolicy != null)
                    {
                        suggestionDto.SuggestedPolicy = selectedPolicy.Name;
                    }
                }

                // Update suggestion properties
                suggestion.SuggestedProcess = suggestionDto.SuggestedProcess;
                suggestion.SuggestedPolicy = suggestionDto.SuggestedPolicy;
                suggestion.MinAverageWeight = suggestionDto.MinAverageWeight;
                suggestion.Budget = suggestionDto.Budget;

                // Update suggestion
                _suggestionManager.UpdateSuggestion(suggestion);
                
                TempData["SuccessMessage"] = "Suggestion updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An unexpected error occurred while updating the suggestion: {ex.Message}");
                // Get all policies for dropdown
                var policies = _policyManager.GetAllPolicies();
                ViewBag.Policies = new SelectList(policies, "Id", "Name", suggestionDto.SelectedPolicyId);
                return View(suggestionDto);
            }
        }

        // GET: Suggestion/Delete/5
        public IActionResult Delete(long id)
        {
            var suggestion = _suggestionManager.GetSuggestionById(id);
            if (suggestion == null)
            {
                return NotFound();
            }

            var suggestionDto = new SuggestionDto
            {
                Id = suggestion.Id,
                SuggestedProcess = suggestion.SuggestedProcess,
                SuggestedPolicy = suggestion.SuggestedPolicy,
                MinAverageWeight = suggestion.MinAverageWeight,
                Budget = suggestion.Budget,
                HasQuizAssociation = suggestion.Quiz != null,
                QuizInfo = suggestion.Quiz != null ? $"Quiz ID: {suggestion.Quiz.Id}, Total Weight: {suggestion.Quiz.TotalWeight}" : ""
            };

            return View(suggestionDto);
        }        // POST: Suggestion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(long id)
        {
            try
            {
                var suggestion = _suggestionManager.GetSuggestionById(id);
                if (suggestion == null)
                {
                    return NotFound();
                }

                // Check if the suggestion has any policies
                if (suggestion.Policies != null && suggestion.Policies.Any())
                {
                    TempData["ErrorMessage"] = "Cannot delete this suggestion because it has associated policies. Please delete the policies first.";
                    return RedirectToAction(nameof(Index));
                }

                // Delete suggestion
                _suggestionManager.DeleteSuggestion(suggestion.Id);
                
                TempData["SuccessMessage"] = "Suggestion deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while deleting the suggestion: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
