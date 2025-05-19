using PanelApp.BL.Domain.citizenPanel;

namespace PanelApp.BL.Domain.meeting;

public class Timeline
{
    public long Id { get; set; }
    public long PanelPageId { get; set; }
    public string Title { get; set; }
    public ICollection<Step> Steps { get; set; }
    public PanelPage PanelPage { get; set; }
}