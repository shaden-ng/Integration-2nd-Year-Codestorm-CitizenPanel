using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models;

public class NewPanelViewModel
{
    //properties
    [Required]
    [MinLength(1)]
    [MaxLength(200)]
    public string Name { get; set; }
    public string Description { get; set; }
    public int Size { get; set; }
    public IFormFile Logo { get; set; } 
}