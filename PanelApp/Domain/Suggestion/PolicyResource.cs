namespace PanelApp.BL.Domain.Suggestion;

public class PolicyResource
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string SuitabilityFeedback { get; set; }
    public string UnsuitabilityFeedback { get; set; }
}