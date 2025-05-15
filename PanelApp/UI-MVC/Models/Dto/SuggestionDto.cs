using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Added for validation attributes

namespace PanelApp.UI.Web.Models.Dto;

public class SuggestionDto
{
    public long Id { get; set; }
      [Required(ErrorMessage = "Voorgesteld proces is vereist.")]
    [Display(Name = "Voorgesteld Proces")]
    public string SuggestedProcess { get; set; }
    
    [Required(ErrorMessage = "Voorgesteld beleid is vereist.")]
    [Display(Name = "Voorgesteld Beleid")]
    public string SuggestedPolicy { get; set; }
    
    [Display(Name = "Selecteer Bestaand Beleid")]
    public long? SelectedPolicyId { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "Minimum gemiddeld gewicht moet een niet-negatief getal zijn.")]
    [Display(Name = "Minimum Gemiddeld Gewicht")]
    public double MinAverageWeight { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "Budget moet een niet-negatief getal zijn.")]
    [Display(Name = "Budget")]
    public decimal Budget { get; set; }

    public IEnumerable<PolicyDto> Policies { get; set; } = new List<PolicyDto>(); 
    
    [Display(Name = "Gekoppeld aan Quiz")]
    public bool HasQuizAssociation { get; set; }
    
    [Display(Name = "Quiz Informatie")]
    public string QuizInfo { get; set; }
}
