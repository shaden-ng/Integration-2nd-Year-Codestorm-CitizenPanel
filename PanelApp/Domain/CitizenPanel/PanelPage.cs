using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.CitizenPanel;

public class PanelPage
{
    public long Id { get; set; }
    public InformationType InformationType { get; set; }
    public Status Status { get; set; }
    public ICollection<Recommendation> Recommendations { get; set; }
    // public ICollection<Report> Report { get; set; }
    
    // Relationship with Post
    public ICollection<Post> Posts { get; set; }
    public Panel Panel { get; set; }
    public Timeline Timeline { get; set; }
}