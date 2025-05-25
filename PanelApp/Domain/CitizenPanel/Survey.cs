using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.User.Role;
namespace PanelApp.BL.Domain.CitizenPanel;

public class Survey
{
    public long Id { get; set; }
    public ICollection<PanelMember> PanelMembers { get; set; }
    public Organization Organization { get; set; }
    public Panel Panel { get; set; }
    public long PanelMemberId { get; set; }
    
    // Google Forms properties
    public string GoogleFormUrl { get; set; }
    public string GoogleFormId { get; set; }
    public string GoogleFormEditUrl { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public bool IsCompleted { get; set; }
}