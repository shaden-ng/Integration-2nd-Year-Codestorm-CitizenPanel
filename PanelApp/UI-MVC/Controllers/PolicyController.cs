using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanelApp.BL.Domain.suggestion;
using PanelApp.UI.Web.Models.Dto;
using PanelApp.BL.PolicyManager;
using PanelApp.BL.SuggestionManager;

namespace PanelApp.UI.Web.Controllers;

[Authorize(Roles = "admin")]
public class PolicyController : Controller
{
    private readonly IPolicyManager _policyManager;
    private readonly ISuggestionManager _suggestionManager;
    
    public PolicyController(IPolicyManager policyManager, ISuggestionManager suggestionManager)
    {
        _policyManager = policyManager;
        _suggestionManager = suggestionManager;
    }

    // GET: Policy
    public IActionResult Index()
    {
        var policies = _policyManager.GetAllPolicies();
        var policyDtos = policies.Select(p => new PolicyDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt,
            ModifiedAt = p.ModifiedAt,
            SuggestionId = p.SuggestionId
        }).ToList();

        return View(policyDtos);
    }

    // GET: Policy/Details/5
    public IActionResult Details(long id)
    {
        var policy = _policyManager.GetPolicyById(id);
        if (policy == null)
        {
            return NotFound();
        }

        var policyDto = new PolicyDto
        {
            Id = policy.Id,
            Name = policy.Name,
            Description = policy.Description,
            IsActive = policy.IsActive,
            CreatedAt = policy.CreatedAt,
            ModifiedAt = policy.ModifiedAt,
            SuggestionId = policy.SuggestionId
        };

        return View(policyDto);
    }

    // GET: Policy/Create
    public IActionResult Create()
    {
        var suggestions = _suggestionManager.GetAllSuggestions();
        if (suggestions == null || !suggestions.Any())
        {
            TempData["Error"] = "No suggestions available to create policies for. Please create suggestions first.";
            return RedirectToAction("Index");
        }

        // Populate suggestions dropdown
        ViewBag.Suggestions = new SelectList(
            suggestions,
            "Id",
            "SuggestedProcess"
        );
        
        return View(new PolicyDto());
    }

    // POST: Policy/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(PolicyDto policyDto)
    {
        // Get suggestions for dropdown in case we need to return to the view
        ViewBag.Suggestions = new SelectList(
            _suggestionManager.GetAllSuggestions(),
            "Id",
            "SuggestedProcess",
            policyDto.SuggestionId
        );

        if (!ModelState.IsValid)
        {
            return View(policyDto);
        }

        var suggestion = _suggestionManager.GetSuggestionById(policyDto.SuggestionId);
        if (suggestion == null)
        {
            ModelState.AddModelError("SuggestionId", "The selected suggestion is not valid.");
            return View(policyDto);
        }

        try
        {
            var policy = new Policy
            {
                Name = policyDto.Name,
                Description = policyDto.Description,
                IsActive = policyDto.IsActive,
                CreatedAt = DateTime.UtcNow,
                SuggestionId = policyDto.SuggestionId,
                Suggestion = suggestion
            };

            _policyManager.AddPolicy(policy);
            TempData["SuccessMessage"] = "Policy created successfully!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"An unexpected error occurred while saving the policy: {ex.Message}");
            return View(policyDto);
        }
    }

    // GET: Policy/Edit/5
    public IActionResult Edit(long id)
    {
        var policy = _policyManager.GetPolicyById(id);
        if (policy == null)
        {
            return NotFound();
        }

        var policyDto = new PolicyDto
        {
            Id = policy.Id,
            Name = policy.Name,
            Description = policy.Description,
            IsActive = policy.IsActive,
            CreatedAt = policy.CreatedAt,
            ModifiedAt = policy.ModifiedAt,
            SuggestionId = policy.SuggestionId,
            SuggestionName = policy.Suggestion?.SuggestedProcess
        };

        return View(policyDto);
    }    // POST: Policy/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(long id, PolicyDto policyDto)
    {
        if (id != policyDto.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var existingPolicy = _policyManager.GetPolicyById(id);
            if (existingPolicy == null)
            {
                return NotFound();
            }

            // Store old name to check if it has changed
            string oldName = existingPolicy.Name;
            
            existingPolicy.Name = policyDto.Name;
            existingPolicy.Description = policyDto.Description;
            existingPolicy.IsActive = policyDto.IsActive;
            existingPolicy.ModifiedAt = DateTime.Now;

            _policyManager.UpdatePolicy(existingPolicy);
            
            // Update all suggestions that reference this policy (when policy name changes)
            if (!string.Equals(oldName, policyDto.Name))
            {
                // Get suggestion associated with this policy
                var suggestion = _suggestionManager.GetSuggestionById(existingPolicy.SuggestionId);
                if (suggestion != null && suggestion.SuggestedPolicy == oldName)
                {
                    suggestion.SuggestedPolicy = policyDto.Name;
                    _suggestionManager.UpdateSuggestion(suggestion);
                }
            }
            
            TempData["SuccessMessage"] = "Beleidsmiddel succesvol bijgewerkt!";
            return RedirectToAction(nameof(Index));
        }
        return View(policyDto);
    }   
    // GET: Policy/Delete/5
    public IActionResult Delete(long id, string returnUrl = null)
    {
        var policy = _policyManager.GetPolicyById(id);
        if (policy == null)
        {
            return NotFound();
        }

        var policyDto = new PolicyDto
        {
            Id = policy.Id,
            Name = policy.Name,
            Description = policy.Description,
            IsActive = policy.IsActive,
            CreatedAt = policy.CreatedAt,
            ModifiedAt = policy.ModifiedAt,
            SuggestionId = policy.SuggestionId
        };

        ViewBag.ReturnUrl = returnUrl;
        return View(policyDto);
    }    // POST: Policy/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(long id, string returnUrl = null)
    {
        var policy = _policyManager.GetPolicyById(id);
        long suggestionId = 0;
        
        if (policy != null)
        {
            suggestionId = policy.SuggestionId;
            _policyManager.DeletePolicy(id);
            TempData["SuccessMessage"] = "Beleidsmiddel succesvol verwijderd!";
        }
        
        // If returnUrl is specified, return to that URL (for example, back to suggestion details)
        if (!string.IsNullOrEmpty(returnUrl))
        {
            return Redirect(returnUrl);
        }
        
        // If no returnUrl but we have the suggestionId and it came from suggestion details
        if (suggestionId > 0 && returnUrl?.Contains("Suggestion/Details") == true)
        {
            return RedirectToAction("Details", "Suggestion", new { id = suggestionId });
        }
        
        // Default: return to policies list
        return RedirectToAction(nameof(Index));
    }
}
