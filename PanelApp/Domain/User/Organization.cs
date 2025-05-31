using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.User.Role;

namespace PanelApp.BL.Domain.User;

public class Organization: IRole
{
    public long Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string OrganizationName { get; set; }
    public string Population { get; set; }
    public string SubmancipalityAmount { get; set; }
    
    [Required]
    public string IdentityUserId { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public ICollection<Panel> Panels { get; set; }
    [Required]
    public AdminPlatform AdminPlatform { get; set; }
    public long AdminPlatformId { get; set; }
    public ICollection<Survey> Surveys { get; set; }
}