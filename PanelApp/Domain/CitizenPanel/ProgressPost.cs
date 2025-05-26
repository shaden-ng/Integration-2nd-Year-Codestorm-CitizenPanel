// ProgressPost.cs
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;

namespace PanelApp.BL.Domain.CitizenPanel;

public class ProgressPost
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public bool IsPublic { get; set; }
    public DateTime CreatedAt { get; set; }
    public long PanelPageId { get; set; }
    public PanelPage PanelPage { get; set; }
    public Recommendation Recommendation { get; set; }
    public bool ShowChart { get; set; }
}