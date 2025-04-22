using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;

namespace PanelApp.UI.Web.Models;

public class NewPanelPageViewModel
{
    public string Title { get; set; }
    public string Description { get; set; }
    public Status Status { get; set; }
    public List<Recommendation> Recommendations { get; set; }
}