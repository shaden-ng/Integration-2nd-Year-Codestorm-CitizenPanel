using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.UI.Web.Models.ViewModel.Suggestion.PolicyResource
{
    public class PolicyResourceViewModel
    {
        public long Id { get; set; }
        
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }
        
        [Display(Name = "Suitability Feedback")]
        public string SuitabilityFeedback { get; set; }
        
        [Display(Name = "Unsuitability Feedback")]
        public string UnsuitabilityFeedback { get; set; }
        
        public IEnumerable<PolicyResourceRule> Rules { get; set; } = new List<PolicyResourceRule>();
    }

    public class PolicyResourceListViewModel
    {
        public IEnumerable<BL.Domain.Suggestion.PolicyResource> PolicyResources { get; set; }
        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }
    }
}
