using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.UI.Web.Models.Dto;

public class VoteDto
{
    public long Id { get; set; }
    public PanelMember PanelMember { get; set; }
    public VoteOption VoteOption { get; set; }
    public long Amount { get; set; }
    public VoteDetailType VoteDetailType { get; set; }
}