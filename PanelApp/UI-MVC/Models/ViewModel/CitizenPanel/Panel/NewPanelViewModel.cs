using System.ComponentModel.DataAnnotations;
using PanelApp.UI.Web.Models.ViewModel.Selection;

namespace PanelApp.UI.Web.Models.ViewModel.CitizenPanel.Panel;

public class NewPanelViewModel
{
    //properties
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; }
    
    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string Description { get; set; }
    
    [Required]
    public int Size { get; set; }
    public IFormFile Logo { get; set; }
    
    public List<NewCriteriaViewModel> Criterias { get; set; } = new List<NewCriteriaViewModel>();
}