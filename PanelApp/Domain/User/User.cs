using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.User.Role;

namespace PanelApp.BL.Domain.User;

public class User: IRoleOwner
{
    public long Id { get; set; }
    public string Name { get; set; }
    public AdminPlatform AdminPlatform { get; set; }
}