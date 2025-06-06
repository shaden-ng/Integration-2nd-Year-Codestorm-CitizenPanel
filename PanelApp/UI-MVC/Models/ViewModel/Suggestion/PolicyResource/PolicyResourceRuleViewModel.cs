using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.UI.Web.Models.ViewModel.Suggestion.PolicyResource
{
    public class PolicyResourceRuleViewModel
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Regelnaam is verplicht")]
        [Display(Name = "Regelnaam")]
        public string RuleName { get; set; }

        [Required(ErrorMessage = "Beleidsbron is verplicht")]
        [Display(Name = "Beleidsbron")]
        public long PolicyResourceId { get; set; }

        [Display(Name = "Beschikbare Beleidsbronnen")]
        public IEnumerable<BL.Domain.Suggestion.PolicyResource> AvailablePolicyResources { get; set; } = new List<BL.Domain.Suggestion.PolicyResource>();

        [Display(Name = "Leidt tot Ongeschiktheid")]
        public bool LeadsToUnsuitability { get; set; }

        [Display(Name = "Advies indien voorwaarde voldaan is")]
        public string AdviceIfConditionMet { get; set; }

        [Display(Name = "Advies indien voorwaarde niet voldaan is")]
        public string AdviceIfConditionNotMet { get; set; }

        [Display(Name = "Regelvoorwaarden")]
        public List<RuleConditionViewModel> Conditions { get; set; } = new List<RuleConditionViewModel>();

        [Display(Name = "Beschikbare Vragen")]
        public IEnumerable<Question> AvailableQuestions { get; set; } = new List<Question>();
    }

    public class RuleConditionViewModel
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Vraag is verplicht")]
        [Display(Name = "Vraag")]
        public long QuestionId { get; set; }

        [Required(ErrorMessage = "Vereiste antwoordwaarde is verplicht")]
        [Display(Name = "Vereiste Antwoordwaarde")]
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
