using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.meeting;

public class Vote
{
    public long Id { get; set; }
    public PanelMember PanelMember { get; set; }
    public VoteOption VoteOption { get; set; }
    public long Amount { get; set; }
    public VoteDetailType VoteDetailType { get; set; }
}
