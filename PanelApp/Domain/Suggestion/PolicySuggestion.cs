namespace PanelApp.BL.Domain.Suggestion;
public class PolicySuggestion
{
    public PolicyResource? Resource { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public bool IsSuitable { get; set; }
    public List<string> ContributingRulesDescriptions { get; set; } 

    public PolicySuggestion()
    {
        Feedback = string.Empty;
        ContributingRulesDescriptions = new List<string>();
    }
}

