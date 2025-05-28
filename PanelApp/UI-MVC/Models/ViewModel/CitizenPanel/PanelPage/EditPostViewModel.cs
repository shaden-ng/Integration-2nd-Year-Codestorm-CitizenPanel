using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.ViewModel.CitizenPanel.PanelPage;

public class EditPostViewModel
{
    public long Id { get; set; }
    
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Title { get; set; }
    [Required]
    public string Content { get; set; }
    public bool IsPublic { get; set; }
    public long PanelPageId { get; set; }
}