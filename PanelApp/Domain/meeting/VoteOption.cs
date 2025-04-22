using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.meeting;

public class VoteOption
{
    public long Id { get; set; }
    public VoteOptionType VoteOptionType { get; set; }
    public Recommendation Recommendation { get; set; }
    public ICollection<Vote> Votes { get; set; }
}