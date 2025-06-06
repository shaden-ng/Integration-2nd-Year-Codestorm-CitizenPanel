using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.Util;

namespace PanelApp.UI.Web.Models.ViewModel.Meeting;

public class NewRecommendationViewModel : IValidatableObject
{
    public long PanelId { get; set; }
    public string PanelName { get; set; }
    public string PanelDescription { get; set; }
    public List<Recommendation> Recommendations { get; set; }
    public Period Period { get; set; }
    public long PanelPageId { get; set; }
    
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