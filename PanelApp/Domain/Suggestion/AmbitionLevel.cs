using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Suggestion;
public class AmbitionLevel
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Naam is verplicht.")]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; } // e.g., "Ambitieniveau Hoog"
    
    [Range(0, int.MaxValue, ErrorMessage = "Minimale score moet een positief getal zijn.")]
    public int MinScore { get; set; }
    
    [Range(0, int.MaxValue, ErrorMessage = "Maximale score moet een positief getal zijn.")]
    public int MaxScore { get; set; }
    public virtual ICollection<ProcessPhase> PhaseDetails { get; set; } = new List<ProcessPhase>();
}
