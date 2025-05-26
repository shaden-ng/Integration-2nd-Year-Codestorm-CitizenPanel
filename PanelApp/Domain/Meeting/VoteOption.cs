using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.Meeting;

public class VoteOption
{
    public long Id { get; set; }
    public VoteOptionType VoteOptionType { get; set; }
    public Recommendation Recommendation { get; set; }
    public ICollection<Vote> Votes { get; set; }
    public long NeutralCount { get; set; }
    public long AgreeCount { get; set; }
    public long DisagreeCount { get; set; }
    public long SupporterCount { get; set; }
    public long OppositionCount { get; set; }
}
