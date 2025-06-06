using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Util;

namespace PanelApp.UI.Web.Models.ViewModel.Meeting;

public class RecommendationViewModel : IValidatableObject
{
    public long Id { get; set; }
    
    [Required(ErrorMessage = "Titel is verplicht.")]
    [StringLength(50, MinimumLength = 3,  ErrorMessage = "Titel moet minstens 3 en maximum 50 karakters hebben.")]
    public string Title { get; set; }
    
    [Required(ErrorMessage = "Beschrijving is verplicht.")]
    [StringLength(500, MinimumLength = 3,  ErrorMessage = "Beschrijving moet minstens 3 en maximum 500 karakters hebben.")]
    public string Description { get; set; }
    public Period Period { get; set; } 
    public long PanelPageId { get; set; }
    public long PanelId { get; set; }
    public Status Status { get; set; }
    public bool IsPublic { get; set; }
    public bool IsExecuted { get; set; }   
    public string Explanation { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var results = new List<ValidationResult>();
        var today = DateTime.UtcNow.Date;

        if (Period != null && Period.EndDate.Date < today)
        {
            results.Add(new ValidationResult(
                "Einddatum mag niet in het verleden liggen.", 
                new[] { nameof(Period.EndDate) }));
        }

        return results;
    }
}