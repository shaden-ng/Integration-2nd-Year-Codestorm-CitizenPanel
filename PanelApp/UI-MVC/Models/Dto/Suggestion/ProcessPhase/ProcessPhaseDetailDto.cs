namespace PanelApp.UI.Web.Models.Dto.Suggestion.ProcessPhase;
public class ProcessPhaseDetailDto
{
    public int Id { get; set; }
    public string ProcessPhaseTypeName { get; set; }
    public string Description { get; set; }
    public decimal EstimatedBudget { get; set; }
    public string PlatformFeatureLinks { get; set; }
}
