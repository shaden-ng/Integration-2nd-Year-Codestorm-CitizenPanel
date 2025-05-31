using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.BL.Domain.Selection;

public class Criteria : IValidatableObject
{
    public long Id { get; set; }
    public bool Crossed { get; set; }
    public bool AskCandidate { get; set; }
    
    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string CriteriaDescription { get; set; }

    public ICollection<CitizenCharacteristic> CitizenCharacteristic { get; set; } = new List<CitizenCharacteristic>();

    // public int Target { get; set; }
    // public int CurrentAmount { get; set; }
    public double Percentage { get; set; } //Double so you can have more specific percentages
    public ICollection<AnswerOption> AnswerOptions { get; set; } = new List<AnswerOption>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        float totalWeight = AnswerOptions.Sum(a => a.Weight);
        if (Math.Abs(totalWeight - 100f) > 0.01f)
        {
            string errorMessage = $"De som van alle percentages voor '{CriteriaDescription ?? "onbekende criteria"}' moet 100 zijn. Momenteel: {totalWeight}.";
            errors.Add(new ValidationResult(errorMessage));
        }

        return errors;
    }
}