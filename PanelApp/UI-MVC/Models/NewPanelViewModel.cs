using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models;

public class NewPanelViewModel
{
    //properties
    [Required]
    [MinLength(1)]
    [MaxLength(200)]
    public string Name { get; set; }
    [Required]
    public string Description { get; set; }
    [Required]
    public int Size { get; set; }
    public IFormFile Logo { get; set; } 
}