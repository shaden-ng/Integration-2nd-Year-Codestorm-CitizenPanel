using Microsoft.AspNetCore.Identity;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.selection;

namespace PanelApp.UI.Web.Models;

public class OrganizationViewModel
{
    public int Id { get; set; }
    public IdentityUser OrganizationUser { get; set; }
    public double Population { get; set; }
    public double SubmancipalityAmount { get; set; }
    public ICollection<Selection> Selections { get; set; }
    public ICollection<Panel> Panels { get; set; }
    public ICollection<OrganizationAdmin> OrganizationAdmins { get; set; }
    public ICollection<Survey> Surveys { get; set; }
}