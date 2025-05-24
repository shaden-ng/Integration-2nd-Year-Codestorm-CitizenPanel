#nullable enable
namespace PanelApp.BL.Domain.Suggestion;
public class PolicyResourceRule
{
    public long Id { get; set; }

    public long PolicyResourceId { get; set; }
    public virtual PolicyResource PolicyResource { get; set; } = null!;
    public virtual ICollection<RuleCondition> Conditions { get; set; } = new List<RuleCondition>();

    // Added properties for rule-based engine
    public string? RuleName { get; set; } // Name of the rule for easier identification/logging
    public string? AdviceIfConditionMet { get; set; } // Feedback text if rule conditions are met
    public string? AdviceIfConditionNotMet { get; set; } // Feedback text if rule conditions are NOT met (optional)
    public bool LeadsToUnsuitability { get; set; } // If true, meeting this rule makes the resource unsuitable
}
