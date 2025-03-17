using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user.role;

namespace PanelApp.BL.Domain.user;

public class User: IRoleOwner
{
    public long Id { get; set; }
    public string Name { get; set; }
    public OrganizationAdmin OrganizationAdmin { get; set; }
}