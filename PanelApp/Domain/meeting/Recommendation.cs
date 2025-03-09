using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.meeting;

public class Recommendation
{
    public String Title { get; set; }
    public String Description { get; set; }
    public Status Status { get; set; }
    public ICollection<VoteOption> VoteOptions { get; set; }
    public long TotalVoteAmount { get; set; }
    public PanelPage PanelPage { get; set; }
}