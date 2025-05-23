using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.Meeting;

public class Recommendation
{
    public long Id { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Titel moet minstens 2 en maximum 50 karakters hebben.")]
    public string Title { get; set; }
    [Required]
    [StringLength(300, MinimumLength = 2, ErrorMessage = "Beschrijving moet minstens 2 en maximum 300 karakters hebben.")]
    public string Description { get; set; }
    public Status Status { get; set; }
    public ICollection<VoteOption> VoteOptions { get; set; } 
    public PanelPage PanelPage { get; set; }
    public Meeting Meeting { get; set; }
    public Period Period { get; set; }
    public VoteOptionType SelectedVoteOptionType { get; set; }
    public bool IsPublic { get; set; }
    
    public bool IsActive()
    {
        return DateTime.Today >= Period.StartDate && DateTime.Today <= Period.EndDate && Status == Status.OPEN;
    }

    public string TimeRemaining
    {
        get
        {
            if (!IsActive()) return Status.CLOSED.ToString();
            
            var timeLeft = Period.EndDate - DateTime.Today;
            if (timeLeft.TotalSeconds <= 0) return Status.CLOSED.ToString();
            
            return $"{timeLeft.Days}d {timeLeft.Hours}h {timeLeft.Minutes}m {timeLeft.Seconds}s";
        }
    }
}