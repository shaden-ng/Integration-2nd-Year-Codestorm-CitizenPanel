using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.meeting;

public class Vote
{
    public int VoteId { get; set; }
    public PanelMember PanelMember { get; set; }
    public Recommendation Recommendation { get; set; }
}