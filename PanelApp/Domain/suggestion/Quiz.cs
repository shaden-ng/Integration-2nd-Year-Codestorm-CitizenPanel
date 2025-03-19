namespace PanelApp.BL.Domain.suggestion;

public class Quiz
{
    public long Id { get; set; }
    public int TotalWeight { get; set; }
    public ICollection<Question> Questions { get; set; }
    public Suggestion Suggestion { get; set; }
    public int SuggestionId { get; set; }
}