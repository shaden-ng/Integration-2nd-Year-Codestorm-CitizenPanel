namespace PanelApp.BL.Domain.suggestion;

public class Quiz
{
    public int TotalWeight { get; set; }
    public ICollection<Question> Questions { get; set; }
    public Suggestion Suggestion { get; set; }
}