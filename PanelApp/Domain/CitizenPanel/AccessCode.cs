using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.CitizenPanel;

public class AccessCode
{
    public long Id { get; set; }
    public string Url { get; set; }
    public string SecurityCode { get; set; }
    public Period Period { get; set; }
    public bool Used { get; set; }
    public ICollection<PanelMember> PanelMembers { get; set; }
    public PanelPage PanelPage { get; set; }
}