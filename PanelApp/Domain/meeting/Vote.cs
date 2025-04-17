using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.meeting;

public class Vote
{
    public long VoteId { get; set; }
    public long SupporterTotalVote { get; set; }
    public long OppositionTotalVote { get; set; }
    public long AgreementTotalVote { get; set; }
    public long DisagreementTotalVote { get; set; }
    public long NeutralTotalVote { get; set; }
    public PanelMember PanelMember { get; set; }
    public Recommendation Recommendation { get; set; }
}