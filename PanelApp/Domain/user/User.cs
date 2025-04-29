using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user.role;

namespace PanelApp.BL.Domain.user;

public class User: IdentityUser, ITenanted
{
    public string Id { get; set; }
    public string Name { get; set; }
    public AdminPlatform AdminPlatform { get; set; }
    [Required]
    public string TenantId { get; set; }
}

