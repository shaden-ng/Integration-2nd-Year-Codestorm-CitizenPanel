namespace PanelApp.BL.Domain.CitizenPanel;

public class Post
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public bool IsPublic { get; set; }
    public DateTime CreatedAt { get; set; }

    // Relationship with PanelPage
    public long PanelPageId { get; set; }
    public PanelPage PanelPage { get; set; }
}