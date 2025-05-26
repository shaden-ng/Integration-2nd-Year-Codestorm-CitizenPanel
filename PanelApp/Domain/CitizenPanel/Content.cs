using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.CitizenPanel;

public class Content
{
    public long Id { get; set; }
    public PanelPage PanelPage { get; set; }
    public InformationType Type { get; set; }
    public VisibilityType Visibility { get; set; }
    public string Value { get; set; }
}