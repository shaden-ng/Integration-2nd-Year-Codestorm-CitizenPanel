using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.user.role;

namespace PanelApp.BL.Domain.user;

public class Admin: IRole
{
    public string Username { get; set; }
    public string Password { get; set; }
    public long Id { get; set; }
    public ICollection<Question> Questions { get; set; }
    public ICollection<Suggestion> Suggestions { get; set; }
    [Required]
    public OrganizationAdmin OrganizationAdmin { get; set; }
}