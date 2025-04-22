using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models;

public class NewPostViewModel
{
    [Required(ErrorMessage = "Titel is verplicht")]
    public string Title { get; set; }
    
    [Required(ErrorMessage = "Inhoud is verplicht")]
    public string Content { get; set; }
    public bool IsPublic { get; set; }
    
    public long PanelPageId { get; set; }
}