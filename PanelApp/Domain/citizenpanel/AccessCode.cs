using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.citizenpanel;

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