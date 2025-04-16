using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.citizenpanel;

public class PanelPage
{
    public long Id { get; set; }
    // public InformationType InformationType { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public Status Status { get; set; }
    public ICollection<Recommendation> Recommendations { get; set; }
    // public ICollection<Report> Report { get; set; }
    public Panel Panel { get; set; }
    public ICollection<AccessCode> AccessCodes { get; set; }
    // public Timeline Timeline { get; set; }
    // public long TimelineId { get; set; }
}