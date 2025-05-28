#nullable enable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.ExplorationManager;
using PanelApp.UI.Web.Models;
using PanelApp.UI.Web.Models.ViewModel.Suggestion.PolicyResource;

namespace PanelApp.UI.Web.Controllers.CitizenPanel
{
    [Authorize(Roles = "admin")] // Assuming only Admins can manage these
    public class AdminPolicyResourceController : Controller
    {
        private readonly IExplorationManager _explorationManager;

        public AdminPolicyResourceController(IExplorationManager explorationManager)
        {
            _explorationManager = explorationManager;
        }

        // GET: AdminPolicyResource
        public IActionResult Index()
        {
            var resources = _explorationManager.GetAllPolicyResources();
            
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"]?.ToString();
            }
            
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"]?.ToString();
            }
            
            return View(resources);
        }

        // GET: AdminPolicyResource/Details/5
        public IActionResult Details(long id)
        {
            var policyResource = _explorationManager.GetPolicyResourceById(id);
            if (policyResource == null)
            {
                return NotFound();
            }
            return View(policyResource);
        }        // GET: AdminPolicyResource/Create
        public IActionResult Create()
        {
            return View(new PolicyResourceViewModel());
        }

        // POST: AdminPolicyResource/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PolicyResourceViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var policyResource = new PolicyResource
                    {
                        Name = viewModel.Name,
                        Description = viewModel.Description,
                        SuitabilityFeedback = viewModel.SuitabilityFeedback,
                        UnsuitabilityFeedback = viewModel.UnsuitabilityFeedback
                    };

                    _explorationManager.CreatePolicyResource(policyResource);
                    TempData["SuccessMessage"] = "Policy resource created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating policy resource: {ex.Message}");
                }
            }
            return View(viewModel);
        }        // GET: AdminPolicyResource/Edit/5
        public IActionResult Edit(long id)
        {
            var policyResource = _explorationManager.GetPolicyResourceById(id);
            if (policyResource == null)
            {
                return NotFound();
            }
            
            var viewModel = new PolicyResourceViewModel
            {
                Id = policyResource.Id,
                Name = policyResource.Name,
                Description = policyResource.Description,
                SuitabilityFeedback = policyResource.SuitabilityFeedback,
                UnsuitabilityFeedback = policyResource.UnsuitabilityFeedback
            };
            
            return View(viewModel);
        }

        // POST: AdminPolicyResource/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(long id, PolicyResourceViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var policyResource = _explorationManager.GetPolicyResourceById(id);
                    if (policyResource == null)
                    {
                        return NotFound();
                    }
                    
                    policyResource.Name = viewModel.Name;
                    policyResource.Description = viewModel.Description;
                    policyResource.SuitabilityFeedback = viewModel.SuitabilityFeedback;
                    policyResource.UnsuitabilityFeedback = viewModel.UnsuitabilityFeedback;
                    
                    _explorationManager.UpdatePolicyResource(policyResource);
                    TempData["SuccessMessage"] = "Policy resource updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating policy resource: {ex.Message}");
                }
            }
            return View(viewModel);
        }

        // GET: AdminPolicyResource/Delete/5
        public IActionResult Delete(long id)
        {
            var policyResource = _explorationManager.GetPolicyResourceById(id);
            if (policyResource == null)
            {
                return NotFound();
            }
            return View(policyResource);
        }        // POST: AdminPolicyResource/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(long id)
        {
            try
            {
                var policyResource = _explorationManager.GetPolicyResourceById(id);
                if (policyResource == null)
                {
                    return NotFound();
                }

                _explorationManager.DeletePolicyResource(id);
                TempData["SuccessMessage"] = "Policy resource deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting policy resource: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
