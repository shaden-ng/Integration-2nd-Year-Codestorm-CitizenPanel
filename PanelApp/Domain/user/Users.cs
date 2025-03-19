using PanelApp.BL.Domain.citizenpanel;

namespace PanelApp.BL.Domain.user;

public class Users: IRoleOwner
{
    public long Id { get; set; }
    public string Name { get; set; }
    public OrganizationAdmin OrganizationAdmin { get; set; }
}