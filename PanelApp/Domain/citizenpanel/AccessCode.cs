using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.citizenpanel;

public class AccessCode
{
    public String Url { get; set; }
    public String SecurityCode { get; set; }
    public Period Period { get; set; }
    public bool Used { get; set; }
    public PanelMember PanelMember { get; set; }
}