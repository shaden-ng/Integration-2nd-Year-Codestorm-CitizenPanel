using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.Dto.Suggestion.AmbitionLevel;

public class AmbitionLevelDto
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Naam is verplicht.")]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; }
    
    [Range(0, int.MaxValue, ErrorMessage = "Minimale score moet een positief getal zijn.")]
    public int MinScore { get; set; }
    
    [Range(0, int.MaxValue, ErrorMessage = "Maximale score moet een positief getal zijn.")]
    public int MaxScore { get; set; }
    public int PhaseDetailsCount { get; set; }
}
