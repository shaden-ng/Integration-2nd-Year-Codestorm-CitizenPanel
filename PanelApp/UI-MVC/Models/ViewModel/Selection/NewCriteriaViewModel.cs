using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.UI.Web.Models.ViewModel.Selection;

public class NewCriteriaViewModel : IValidatableObject
{
    public bool AskCandidate { get; set; }
    public bool Crossed { get; set; }
    
    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string CriteriaDescription { get; set; }
    public List<CitizenCharacteristic> CitizenCharacteristic { get; set; } = new List<CitizenCharacteristic>();
    public List<AnswerOption> AnswerOptions { get; set; } = new List<AnswerOption>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        float totalWeight = AnswerOptions.Sum(a => a.Weight);
        if (totalWeight != 100)
        {
            string errorMessage =
                $"De som van alle percentages voor '{CriteriaDescription ?? "onbekende criteria"}' moet 100 zijn. Momenteel: {totalWeight}.";
            errors.Add(new ValidationResult(errorMessage));
        }

        return errors;
    }
}