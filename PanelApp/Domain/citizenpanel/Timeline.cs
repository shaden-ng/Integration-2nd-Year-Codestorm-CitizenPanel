using PanelApp.BL.Domain.meeting;

namespace PanelApp.BL.Domain.citizenpanel;

public class Timeline
{
    public long Id { get; set; }
    public Meeting Meeting { get; set; }
    public PanelPage PanelPage { get; set; }
    public ICollection<Step> Steps { get; set; }
    public int PanelPageId { get; set; }
    public int MeetingId { get; set; }
}