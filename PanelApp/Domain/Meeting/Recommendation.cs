using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.Meeting;

public class Recommendation : IValidatableObject
{
    public long Id { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Titel moet minstens 2 en maximum 50 karakters hebben.")]
    public string Title { get; set; }
    [Required]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Beschrijving moet minstens 3 en maximum 500 karakters hebben.")]
    public string Description { get; set; }
    public Status Status { get; set; }
    public ICollection<VoteOption> VoteOptions { get; set; } 
    public PanelPage PanelPage { get; set; }
    public Meeting Meeting { get; set; }
    public Period Period { get; set; }
    public VoteOptionType SelectedVoteOptionType { get; set; }
    public bool IsPublic { get; set; }
    public bool IsExecuted { get; set; }
    public string Explanation { get; set; }
    public double? MajorityThresholdPercentage { get; set; }

    public bool IsActive()
    {
        var now = DateTime.Now;
        return now >= Period.StartDate && now <= Period.EndDate && Status == Status.OPEN;
    }

    public string TimeRemaining()
    {
        var now = DateTime.Now;
        if (!IsActive()) return Status.CLOSED.ToString();
        
        var timeLeft = Period.EndDate - now;
        if (timeLeft.TotalSeconds <= 0) return Status.CLOSED.ToString();

        return $"{timeLeft.Days}d {timeLeft.Hours}h {timeLeft.Minutes}m {timeLeft.Seconds}s";
    }
    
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