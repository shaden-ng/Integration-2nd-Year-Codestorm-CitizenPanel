using PanelApp.BL.Domain.User;

namespace PanelApp.UI.Web.Models.Dto.Meeting;

public class VoteDto {
    public long Id { get; set; }
    public PanelMember PanelMember { get; set; }
    public long Amount { get; set; }
    public string VoteType { get; set; }
}
