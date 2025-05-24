namespace PanelApp.BL.Domain.Suggestion;
public class AmbitionLevel
{
    public int Id { get; set; }
    public string Name { get; set; } // e.g., "Ambitieniveau Hoog"
    public int MinScore { get; set; }
    public int MaxScore { get; set; }
    public virtual ICollection<ProcessPhase> PhaseDetails { get; set; } = new List<ProcessPhase>();
}
