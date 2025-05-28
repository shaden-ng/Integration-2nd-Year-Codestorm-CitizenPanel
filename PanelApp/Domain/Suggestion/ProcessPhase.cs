using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PanelApp.BL.Domain.Suggestion;

public class ProcessPhase
{
    public int Id { get; set; }
    
    [StringLength(50, MinimumLength = 3)]
    public string Description { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal EstimatedBudget { get; set; }
    public string PlatformFeatureLinks { get; set; } //Optional
    
    public int AmbitionLevelId { get; set; }
    public virtual AmbitionLevel AmbitionLevel { get; set; }

    public int ProcessPhaseTypeId { get; set; }
    public virtual ProcessPhaseType ProcessPhaseType { get; set; }
}
