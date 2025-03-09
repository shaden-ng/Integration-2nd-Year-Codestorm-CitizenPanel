using PanelApp.BL.Domain.citizenpanel;

namespace PanelApp.BL.Domain.meeting;

public class Report
{
    public String Text { get; set; }
    public Recommendation Result { get; set; }
    public String File { get; set; }
    public PanelPage PanelPage { get; set; }
}