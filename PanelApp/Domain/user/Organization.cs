using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user.role;

namespace PanelApp.BL.Domain.user;

public class Organization: ITenanted
{
    public long Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public double Population { get; set; }
    public double SubmancipalityAmount { get; set; }
    // public ICollection<Selection> Selections { get; set; }
    public ICollection<Panel> Panels { get; set; }
    [Required]
    public AdminPlatform AdminPlatform { get; set; }
    public ICollection<Survey> Surveys { get; set; }
    public string TenantId { get; set; }
}

