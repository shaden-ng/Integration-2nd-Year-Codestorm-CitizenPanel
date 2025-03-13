using PanelApp.BL.Domain.citizenpanel;

namespace PanelApp.BL.Domain.user;

public class User: IRoleOwner
{
    public int Id { get; set; }
    public string Name { get; set; }
    public OrganizationAdmin OrganizationAdmin { get; set; }
}