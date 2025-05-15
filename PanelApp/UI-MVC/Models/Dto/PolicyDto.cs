using System;
using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.Dto;

public class PolicyDto
{
    public long Id { get; set; }
      [Required(ErrorMessage = "Beleidsnaam is vereist")]
    [StringLength(100, ErrorMessage = "Naam mag niet langer zijn dan 100 karakters")]
    [Display(Name = "Naam")]
    public string Name { get; set; }
    
    [Required(ErrorMessage = "Beschrijving is vereist")]
    [Display(Name = "Beschrijving")]
    public string Description { get; set; }
    
    [Display(Name = "Actief")]
    public bool IsActive { get; set; } = true;
    
    [Display(Name = "Aangemaakt Op")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    [Display(Name = "Gewijzigd Op")]
    public DateTime? ModifiedAt { get; set; }
    
    [Required(ErrorMessage = "Een suggestie moet geselecteerd worden")]
    [Display(Name = "Suggestie ID")]
    public long SuggestionId { get; set; }
    
    [Display(Name = "Suggestie Naam")]
    public string SuggestionName { get; set; }
}
