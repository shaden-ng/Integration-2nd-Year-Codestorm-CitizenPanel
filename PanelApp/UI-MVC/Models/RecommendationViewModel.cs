using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;

namespace PanelApp.UI.Web.Models;

public class RecommendationViewModel : IValidatableObject
{
    public long Id { get; set; }
    [Required(ErrorMessage = "Titel is verplicht.")]
    [StringLength(50, MinimumLength = 2,  ErrorMessage = "Titel moet minstens 2 en maximum 100 karakters hebben.")]
    public string Title { get; set; }
    [Required(ErrorMessage = "Beschrijving is verplicht.")]
    [StringLength(300, MinimumLength = 2,  ErrorMessage = "Beschrijving moet minstens 2 en maximum 300 karakters hebben.")]
    public string Description { get; set; }
    public Period Period { get; set; } 
    public long PanelPageId { get; set; }
    public long PanelId { get; set; }
    public Status Status { get; set; }
    public bool IsPublic { get; set; }
    public bool IsExecuted { get; set; }   
    public string Explanation { get; set; }
    public double? MajorityThresholdPercentage { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var results = new List<ValidationResult>();
        var now = DateTime.Now;

        if (!IsExecuted)
        {
            if (Period.StartDate < now)
            {
                results.Add(new ValidationResult(
                    "Begin datum en tijd kunnen niet in het verleden zijn",
                    new[] { "Period.StartDate" }));
            }
            if (Period.EndDate == Period.StartDate)
            {
                results.Add(new ValidationResult(
                    "Einddatum en tijd mogen niet gelijk zijn aan de startdatum en tijd",
                    new[] { "Period.EndDate" }));
            }
            else if (Period.StartDate > Period.EndDate)
            {
                results.Add(new ValidationResult(
                    "De startdatum en tijd moeten vóór de einddatum en tijd liggen.",
                    new[] { "Period.StartDate", "Period.EndDate" }));
            }
        }

        return results;
    }
}