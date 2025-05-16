using System.Collections.Generic;

namespace PanelApp.BL.Domain.suggestion;

public class AmbitionLevel
{
    public int Id { get; set; }
    public string Name { get; set; } // e.g., "Ambitieniveau Hoog"
    public int MinScore { get; set; } // e.g., 10
    public int MaxScore { get; set; } // e.g., 30
    public virtual ICollection<ProcessPhaseDetail> PhaseDetails { get; set; } = new List<ProcessPhaseDetail>();
}
