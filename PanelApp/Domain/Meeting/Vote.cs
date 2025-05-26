using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.Meeting;

public class Vote
{
    public long Id { get; set; }
    public PanelMember PanelMember { get; set; }
    public VoteOption VoteOption { get; set; }
    public long Amount { get; set; }
    public VoteDetailType VoteDetailType { get; set; }
}
