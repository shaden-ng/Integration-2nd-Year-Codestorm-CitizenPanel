using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Added for validation attributes

namespace PanelApp.UI.Web.Models.Dto;

public class SuggestionDto
{
    public long Id { get; set; }
    
    [Required(ErrorMessage = "Suggested process is required.")]
    public string SuggestedProcess { get; set; }
    
    [Required(ErrorMessage = "Suggested policy is required.")]
    public string SuggestedPolicy { get; set; }
    
    [Display(Name = "Select Existing Policy")]
    public long? SelectedPolicyId { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "Minimum average weight must be a non-negative number.")]
    public double MinAverageWeight { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "Budget must be a non-negative number.")]    public decimal Budget { get; set; }

    public IEnumerable<PolicyDto> Policies { get; set; } = new List<PolicyDto>(); 
    
    [Display(Name = "Associated with Quiz")]
    public bool HasQuizAssociation { get; set; }
    
    [Display(Name = "Quiz Information")]
    public string QuizInfo { get; set; }
}
