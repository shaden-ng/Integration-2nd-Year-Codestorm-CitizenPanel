using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Suggestion;

public class PolicyResource
{
    public long Id { get; set; }
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; }
    [StringLength(500)]
    public string Description { get; set; }
    [StringLength(500)]
    public string SuitabilityFeedback { get; set; }
    [StringLength(500)]
    public string UnsuitabilityFeedback { get; set; }
}