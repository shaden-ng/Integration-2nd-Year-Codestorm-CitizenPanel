using System.ComponentModel.DataAnnotations.Schema;

namespace PanelApp.BL.Domain.suggestion;

public class ProcessPhaseDetail
{
    public int Id { get; set; }
    public string Description { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal EstimatedBudget { get; set; }
    public string PlatformFeatureLinks { get; set; } //Optional
    
    public int AmbitionLevelId { get; set; }
    public virtual AmbitionLevel AmbitionLevel { get; set; }

    public int ProcessPhaseTypeId { get; set; }
    public virtual ProcessPhaseType ProcessPhaseType { get; set; }
}
