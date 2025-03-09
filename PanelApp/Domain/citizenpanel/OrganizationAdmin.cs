using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.citizenpanel;

public class OrganizationAdmin
{
    public Period Period { get; set; }
    public Admin Admin { get; set; }
    public Organization Organization { get; set; }
}