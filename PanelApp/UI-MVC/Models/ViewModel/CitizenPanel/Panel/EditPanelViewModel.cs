using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.ViewModel.CitizenPanel.Panel;

public class EditPanelViewModel
{
    public long Id { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; }
    [Required]
    [StringLength(500)]
    public string Description { get; set; }
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid size.")]
    public int Size { get; set; }
    public string ExistingLogo { get; set; } // To display the current logo if no new one is uploaded
    public IFormFile Logo { get; set; } // For uploading a new logo
    public bool IsPublic { get; set; }
}