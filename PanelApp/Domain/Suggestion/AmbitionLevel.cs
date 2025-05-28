using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Suggestion;
public class AmbitionLevel
{
    public int Id { get; set; }
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; } // e.g., "Ambitieniveau Hoog"
    public int MinScore { get; set; }
    public int MaxScore { get; set; }
    public virtual ICollection<ProcessPhase> PhaseDetails { get; set; } = new List<ProcessPhase>();
}
