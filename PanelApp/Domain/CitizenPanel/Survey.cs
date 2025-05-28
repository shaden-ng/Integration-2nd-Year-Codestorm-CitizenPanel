using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.User.Role;
namespace PanelApp.BL.Domain.CitizenPanel;

public class Survey
{
    public long Id { get; set; }
    public ICollection<PanelMember> PanelMembers { get; set; }
    [Required]
    public Organization Organization { get; set; }
    [Required]
    public Panel Panel { get; set; }
    public long PanelMemberId { get; set; }
}