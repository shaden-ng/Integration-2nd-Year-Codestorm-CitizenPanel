namespace PanelApp.UI.Web.Models;

public class EditPostViewModel
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public bool IsPublic { get; set; }
    public long PanelPageId { get; set; }
    public long PanelId { get; set; }
}