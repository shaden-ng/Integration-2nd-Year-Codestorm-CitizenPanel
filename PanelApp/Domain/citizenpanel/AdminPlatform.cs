using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.citizenpanel;

public class AdminPlatform
{
    [Key]
    public long Id { get; set; }
    public ICollection<Admin> Admins{ get; set; }  
    public ICollection<Organization> Organizations { get; set; }
}