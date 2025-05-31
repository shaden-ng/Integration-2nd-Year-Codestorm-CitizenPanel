using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.UI.Web.Models.ViewModel.Suggestion.PolicyResource
{
    public class PolicyResourceRuleViewModel
    {
        public long Id { get; set; }
        
        [Required(ErrorMessage = "Rule name is required")]
        [Display(Name = "Rule Name")]
        public string RuleName { get; set; }
        
        [Required(ErrorMessage = "Policy resource is required")]
        [Display(Name = "Policy Resource")]
        public long PolicyResourceId { get; set; }
        
        [Display(Name = "Available Policy Resources")]
        public IEnumerable<BL.Domain.Suggestion.PolicyResource> AvailablePolicyResources { get; set; } = new List<BL.Domain.Suggestion.PolicyResource>();
        
        [Display(Name = "Leads to Unsuitability")]
        public bool LeadsToUnsuitability { get; set; }
        
        [Display(Name = "Advice If Condition Met")]
        public string AdviceIfConditionMet { get; set; }
        
        [Display(Name = "Advice If Condition Not Met")]
        public string AdviceIfConditionNotMet { get; set; }
        
        [Display(Name = "Rule Conditions")]
        public List<RuleConditionViewModel> Conditions { get; set; } = new List<RuleConditionViewModel>();
        
        [Display(Name = "Available Questions")]
        public IEnumerable<Question> AvailableQuestions { get; set; } = new List<Question>();
    }
    
    public class RuleConditionViewModel
    {
        public long Id { get; set; }
        
        [Required(ErrorMessage = "Question is required")]
        [Display(Name = "Question")]
        public long QuestionId { get; set; }
        
        [Required(ErrorMessage = "Required answer value is required")]
        [Display(Name = "Required Answer Value")]
        public string RequiredAnswerValue { get; set; }
    }
    
    public class PolicyResourceRuleListViewModel
    {
        public IEnumerable<PolicyResourceRule> Rules { get; set; }
        public long? PolicyResourceId { get; set; }
        public string PolicyResourceName { get; set; }
        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }
    }
}
