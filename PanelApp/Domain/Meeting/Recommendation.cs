using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.Meeting;

//check of timeremaining mag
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
    public bool IsExecuted { get; set; }
    public string Explanation { get; set; }

    public bool IsActive()
    {
        var now = DateTime.Now;
        return now >= Period.StartDate && now <= Period.EndDate && Status == Status.OPEN;
    }

    public string TimeRemaining
    {
        get
        {
            var now = DateTime.Now;
            if (!IsActive()) return Status.CLOSED.ToString();

            var timeLeft = Period.EndDate - now;
            if (timeLeft.TotalSeconds <= 0) return Status.CLOSED.ToString();

            return $"{timeLeft.Days}d {timeLeft.Hours}h {timeLeft.Minutes}m {timeLeft.Seconds}s";
        }
    }
}