using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.ViewModel.CitizenPanel.PanelPage;

public class NewPostViewModel
{
    [Required(ErrorMessage = "Titel is verplicht")]
    [StringLength(50, MinimumLength = 3)]
    public string Title { get; set; }
    
    [Required(ErrorMessage = "Inhoud is verplicht")]
    public string Content { get; set; }
    public bool IsPublic { get; set; }
    public long PanelPageId { get; set; }
}