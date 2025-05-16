using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user.role;

namespace PanelApp.BL.Domain.user;

public class Organization: IRole
{
    public long Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string OrganizationName { get; set; }
    public double Population { get; set; }
    public double SubmancipalityAmount { get; set; }
    // public ICollection<Selection> Selections { get; set; }
    public ICollection<Panel> Panels { get; set; }
    [Required]
    public AdminPlatform AdminPlatform { get; set; }
    public ICollection<Survey> Surveys { get; set; }
    public string Submunicipality { get; set; }
}