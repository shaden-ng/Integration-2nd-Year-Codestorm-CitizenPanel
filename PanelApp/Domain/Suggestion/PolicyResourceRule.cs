#nullable enable
namespace PanelApp.BL.Domain.Suggestion;
public class PolicyResourceRule
{
    public long Id { get; set; }

    public long PolicyResourceId { get; set; }
    public virtual PolicyResource PolicyResource { get; set; } = null!;
    public virtual ICollection<RuleCondition> Conditions { get; set; } = new List<RuleCondition>();
    public string? RuleName { get; set; } 
    public string? AdviceIfConditionMet { get; set; } 
    public string? AdviceIfConditionNotMet { get; set; }
    public bool LeadsToUnsuitability { get; set; } 
}
