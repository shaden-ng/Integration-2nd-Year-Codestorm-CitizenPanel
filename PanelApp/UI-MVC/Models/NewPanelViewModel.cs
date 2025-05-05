using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.util;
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
    
    // public PanelCriteria PanelCriterias { get; set; }
    public List<Criteria> Criterias { get; set; } = new List<Criteria>();
}