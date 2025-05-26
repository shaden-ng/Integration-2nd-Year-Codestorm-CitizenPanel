using PanelApp.BL.Domain.CitizenPanel;

namespace PanelApp.BL.Domain.Meeting;

public class Timeline
{
    public long Id { get; set; }
    public long PanelPageId { get; set; }
    public string Title { get; set; }
    public ICollection<Step> Steps { get; set; }
    public PanelPage PanelPage { get; set; }
}