using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.citizenPanel;

public class AdminPlatform
{
    [Key]
    public long Id { get; set; }
    public ICollection<Admin> Admins{ get; set; }  
    public ICollection<Organization> Organizations { get; set; }
}