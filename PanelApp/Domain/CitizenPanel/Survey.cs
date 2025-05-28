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
    public string GoogleFormUrl { get; set; }
    public string GoogleFormId { get; set; }
    public string GoogleFormEditUrl { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public bool IsCompleted { get; set; }
}