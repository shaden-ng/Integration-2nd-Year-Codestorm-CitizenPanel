using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.suggestion;

namespace PanelApp.BL.Domain.user;

public class Admin
{
    public int AdminId { get; set; }
    public ICollection<Question> Questions { get; set; }
    public ICollection<Suggestion> Suggestions { get; set; }
    public OrganizationAdmin OrganizationAdmin { get; set; }
}