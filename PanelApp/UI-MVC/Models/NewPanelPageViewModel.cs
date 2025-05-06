using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;

namespace PanelApp.UI.Web.Models;

public class NewPanelPageViewModel : IValidatableObject
{
    public long PanelId { get; set; }
    public string PanelName { get; set; }
    public string PanelDescription { get; set; }
    // public string Title { get; set; }
    // public string Description { get; set; }
    public Status Status { get; set; }
    public List<Recommendation> Recommendations { get; set; }
    public Period Period { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> results
            = new List<ValidationResult>();
        if (Recommendations[0].Period.StartDate < DateTime.Today)
        {
            results.Add(new ValidationResult("Begin datum kan niet in het verleden zijn",
                new[] { "Recommendations[0].Period.StartDate" }));
        }
        if (Recommendations[0].Period.EndDate < Recommendations[0].Period.StartDate)
        {
            results.Add(new ValidationResult("Einddatum kan niet voor start datum zijn",
                new[] { "Recommendations[0].Period.EndDate" }));
        }
        
        return results;
    }
}