using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.User.Role;

namespace PanelApp.BL.Domain.CitizenPanel;

public class AdminPlatform
{
    [Key]
    public long Id { get; set; }
    public ICollection<Admin> Admins{ get; set; }  
    public ICollection<Organization> Organizations { get; set; }
}