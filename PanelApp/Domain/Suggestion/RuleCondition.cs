namespace PanelApp.BL.Domain.Suggestion;

public class RuleCondition
{
    public long Id { get; set; }

    public long PolicyResourceRuleId { get; set; }
    public virtual PolicyResourceRule PolicyResourceRule { get; set; } = null!;

    public long QuestionId { get; set; } 
    
    public string RequiredAnswerValue { get; set; } = string.Empty;
}