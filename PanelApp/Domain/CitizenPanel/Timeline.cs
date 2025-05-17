using PanelApp.BL.Domain.meeting;

namespace PanelApp.BL.Domain.citizenPanel;

public class Timeline
{
    public long Id { get; set; }
    public Meeting Meeting { get; set; }
    public PanelPage PanelPage { get; set; }
    public ICollection<Step> Steps { get; set; }
    // public long PanelPageId { get; set; }
    // public long MeetingId { get; set; }
}