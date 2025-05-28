using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.Util;
using PanelApp.UI.Web.Models.Dto;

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
    public PanelPage PanelPage { get; set; }
    public List<NewCriteriaViewModel> Criterias { get; set; } = new List<NewCriteriaViewModel>();
}