using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.User.Role;

public interface IRole
{
    [StringLength(50, MinimumLength = 3)]
    public String Username { get; set; }
    
    [StringLength(50, MinimumLength = 3)]
    public String Password { get; set; }
    
}