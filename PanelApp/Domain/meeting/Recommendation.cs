using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.meeting;

public class Recommendation
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public Status Status { get; set; }
    public ICollection<VoteOption> VoteOptions { get; set; } 
    public PanelPage PanelPage { get; set; }
    public Meeting Meeting { get; set; }
    // public Chart Chart { get; set; }
    public string SelectedVoteOptionType { get; set; }
}