using System;
using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.Dto;

public class PolicyDto
{
    public long Id { get; set; }
    
    [Required(ErrorMessage = "Policy name is required")]
    [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
    public string Name { get; set; }
    
    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public DateTime? ModifiedAt { get; set; }
    
    [Required(ErrorMessage = "A suggestion must be selected")]
    public long SuggestionId { get; set; }
    public string SuggestionName { get; set; } 
}
