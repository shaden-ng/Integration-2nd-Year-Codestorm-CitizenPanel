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
    public double? MajorityThresholdPercentage { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var results = new List<ValidationResult>();
        var now = DateTime.Now;

        var startDate = Recommendations[0].Period.StartDate;
        var endDate = Recommendations[0].Period.EndDate;

        if (startDate < now)
        {
            results.Add(new ValidationResult(
                "Begin datum en tijd kunnen niet in het verleden zijn",
                new[] { "Recommendations[0].Period.StartDate" }));
        }

        if (endDate == startDate)
        {
            results.Add(new ValidationResult(
                "Einddatum en tijd mogen niet gelijk zijn aan de startdatum en tijd",
                new[] { "Recommendations[0].Period.EndDate" }));
        }
        else if (startDate > endDate)
        {
            results.Add(new ValidationResult(
                "De startdatum en tijd moeten vóór de einddatum en tijd liggen.",
                new[] { "Recommendations[0].Period.StartDate", "Recommendations[0].Period.EndDate" }));
        }
        return results;
    }
}