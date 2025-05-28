using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.CitizenPanel;

public class Post
{
    public long Id { get; set; }
    
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Title { get; set; }
    
    [Required(ErrorMessage = "Inhoud is verplicht")]
    public string Content { get; set; }
    public bool IsPublic { get; set; }
    public DateTime CreatedAt { get; set; }

    // Relationship with PanelPage
    public long PanelPageId { get; set; }
    public PanelPage PanelPage { get; set; }
}