using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.User.Role;

namespace PanelApp.BL.Domain.User;

public class User: IRole
{
    public long Id { get; set; }
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; }
    public AdminPlatform AdminPlatform { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}