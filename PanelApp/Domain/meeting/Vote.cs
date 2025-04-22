using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.meeting;

public class Vote
{
    public long Id { get; set; }
    public PanelMember PanelMember { get; set; }
    public VoteOption VoteOption { get; set; }
    public long Amount { get; set; }
    public string VoteType { get; set; }
}
