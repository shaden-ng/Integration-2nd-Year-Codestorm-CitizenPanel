#nullable enable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.ExplorationManager;
using PanelApp.BL.QuizManager;
using PanelApp.UI.Web.Models;
using PanelApp.UI.Web.Models.ViewModel.Suggestion.PolicyResource;

namespace PanelApp.UI.Web.Controllers.CitizenPanel
{
    [Authorize(Roles = "admin")]
    public class AdminPolicyResourceRuleController : Controller
    {
        private readonly IExplorationManager _explorationManager;
        private readonly IQuizManager _quizManager;

        public AdminPolicyResourceRuleController(IExplorationManager explorationManager, IQuizManager quizManager)
        {
            _explorationManager = explorationManager;
            _quizManager = quizManager;
        }

        // GET: AdminPolicyResourceRule
        public IActionResult Index(long? policyResourceId)
        {
            if (!policyResourceId.HasValue)
            {
                return RedirectToAction("Index", "AdminPolicyResource");
            }

            var policyResource = _explorationManager.GetPolicyResourceById(policyResourceId.Value);
            if (policyResource == null)
            {
                return NotFound();
            }

            var rules = _explorationManager.GetRulesForPolicyResource(policyResourceId.Value);
            
            var viewModel = new PolicyResourceRuleListViewModel
            {
                Rules = rules,
                PolicyResourceId = policyResourceId,
                PolicyResourceName = policyResource.Name,
                SuccessMessage = TempData["SuccessMessage"]?.ToString(),
                ErrorMessage = TempData["ErrorMessage"]?.ToString()
            };

            return View(viewModel);
        }

        // GET: AdminPolicyResourceRule/Details/5
        public IActionResult Details(long id)
        {
            var rule = _explorationManager.GetPolicyResourceRuleById(id);
            if (rule == null)
            {
                return NotFound();
            }
            return View(rule);
        }

        // GET: AdminPolicyResourceRule/Create
        public IActionResult Create(long policyResourceId)
        {
            var policyResource = _explorationManager.GetPolicyResourceById(policyResourceId);
            if (policyResource == null)
            {
                return NotFound();
            }

            var availableQuestions = _quizManager.GetAllQuestions();
            
            var viewModel = new PolicyResourceRuleViewModel
            {
                PolicyResourceId = policyResourceId,
                AvailablePolicyResources = new List<PolicyResource> { policyResource },
                AvailableQuestions = availableQuestions,
                Conditions = new List<RuleConditionViewModel>()
            };

            return View(viewModel);
        }

        // POST: AdminPolicyResourceRule/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PolicyResourceRuleViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var rule = new PolicyResourceRule
                    {
                        RuleName = viewModel.RuleName,
                        PolicyResourceId = viewModel.PolicyResourceId,
                        LeadsToUnsuitability = viewModel.LeadsToUnsuitability,
                        AdviceIfConditionMet = viewModel.AdviceIfConditionMet,
                        AdviceIfConditionNotMet = viewModel.AdviceIfConditionNotMet,                        
                        Conditions = viewModel.Conditions.Select(c => new RuleCondition
                        {
                            QuestionId = c.QuestionId,
                            RequiredAnswerValue = c.RequiredAnswerValue
                        }).ToList()
                    };

                    _explorationManager.CreatePolicyResourceRule(rule);
                    TempData["SuccessMessage"] = "Rule created successfully.";
                    return RedirectToAction(nameof(Index), new { policyResourceId = viewModel.PolicyResourceId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating rule: {ex.Message}");
                }
            }

            // If we got this far, something failed; redisplay form
            var policyResource = _explorationManager.GetPolicyResourceById(viewModel.PolicyResourceId);
            viewModel.AvailablePolicyResources = policyResource != null 
                ? new List<PolicyResource> { policyResource } 
                : new List<PolicyResource>();
                
            viewModel.AvailableQuestions = _quizManager.GetAllQuestions();
            return View(viewModel);
        }

        // GET: AdminPolicyResourceRule/Edit/5
        public IActionResult Edit(long id)
        {
            var rule = _explorationManager.GetPolicyResourceRuleById(id);
            if (rule == null)
            {
                return NotFound();
            }

            var viewModel = new PolicyResourceRuleViewModel
            {
                Id = rule.Id,
                RuleName = rule.RuleName,
                PolicyResourceId = rule.PolicyResourceId,
                LeadsToUnsuitability = rule.LeadsToUnsuitability,
                AdviceIfConditionMet = rule.AdviceIfConditionMet,
                AdviceIfConditionNotMet = rule.AdviceIfConditionNotMet,
                Conditions = rule.Conditions?.Select(c => new RuleConditionViewModel
                {
                    Id = c.Id,
                    QuestionId = c.QuestionId,
                    RequiredAnswerValue = c.RequiredAnswerValue
                }).ToList() ?? new List<RuleConditionViewModel>(),
                AvailableQuestions = _quizManager.GetAllQuestions()
            };

            var policyResource = _explorationManager.GetPolicyResourceById(rule.PolicyResourceId);
            viewModel.AvailablePolicyResources = policyResource != null 
                ? new List<PolicyResource> { policyResource } 
                : new List<PolicyResource>();

            return View(viewModel);
        }

        // POST: AdminPolicyResourceRule/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(long id, PolicyResourceRuleViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingRule = _explorationManager.GetPolicyResourceRuleById(id);
                    if (existingRule == null)
                    {
                        return NotFound();
                    }

                    existingRule.RuleName = viewModel.RuleName;
                    existingRule.PolicyResourceId = viewModel.PolicyResourceId;
                    existingRule.LeadsToUnsuitability = viewModel.LeadsToUnsuitability;
                    existingRule.AdviceIfConditionMet = viewModel.AdviceIfConditionMet;
                    existingRule.AdviceIfConditionNotMet = viewModel.AdviceIfConditionNotMet;

                    // Update conditions
                    existingRule.Conditions = viewModel.Conditions.Select(c => new RuleCondition
                    {
                        Id = c.Id,
                        QuestionId = c.QuestionId,
                        RequiredAnswerValue = c.RequiredAnswerValue,
                        PolicyResourceRuleId = existingRule.Id
                    }).ToList();

                    _explorationManager.UpdatePolicyResourceRule(existingRule);
                    TempData["SuccessMessage"] = "Rule updated successfully.";
                    return RedirectToAction(nameof(Index), new { policyResourceId = viewModel.PolicyResourceId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating rule: {ex.Message}");
                }
            }

            // If we got this far, something failed; redisplay form
            var policyResource = _explorationManager.GetPolicyResourceById(viewModel.PolicyResourceId);
            viewModel.AvailablePolicyResources = policyResource != null 
                ? new List<PolicyResource> { policyResource } 
                : new List<PolicyResource>();
                
            viewModel.AvailableQuestions = _quizManager.GetAllQuestions();
            return View(viewModel);
        }

        // GET: AdminPolicyResourceRule/Delete/5
        public IActionResult Delete(long id)
        {
            var rule = _explorationManager.GetPolicyResourceRuleById(id);
            if (rule == null)
            {
                return NotFound();
            }
            return View(rule);
        }

        // POST: AdminPolicyResourceRule/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(long id)
        {
            var rule = _explorationManager.GetPolicyResourceRuleById(id);
            if (rule == null)
            {
                return NotFound();
            }

            var policyResourceId = rule.PolicyResourceId;
            
            try
            {
                _explorationManager.DeletePolicyResourceRule(id);
                TempData["SuccessMessage"] = "Rule deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting rule: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Index), new { policyResourceId });
        }

        // AJAX methods for dynamic condition adding
        [HttpPost]
        public IActionResult AddCondition()
        {
            var questions = _quizManager.GetAllQuestions();
            ViewBag.Questions = questions;
            return PartialView("_ConditionPartial", new RuleConditionViewModel());
        }
    }
}
