using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;

namespace PanelApp.UI.Web.Models;

public class TimelineViewModel
{
    public long Id { get; set; }
    public long PanelPageId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public Meeting Meeting { get; set; }
    public PanelPage PanelPage { get; set; }
    public List<StepViewModel> Steps { get; set; }
}
