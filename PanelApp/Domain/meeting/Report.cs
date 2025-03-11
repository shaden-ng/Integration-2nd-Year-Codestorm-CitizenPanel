using PanelApp.BL.Domain.citizenpanel;

namespace PanelApp.BL.Domain.meeting;

public class Report
{
    public string Text { get; set; }
    public Recommendation Result { get; set; }
    public string File { get; set; }
    public PanelPage PanelPage { get; set; }
    public Meeting Meeting { get; set; }
}