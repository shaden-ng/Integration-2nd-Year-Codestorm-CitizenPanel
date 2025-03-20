namespace PanelApp.BL.Domain.suggestion;

public class Quiz
{
    public long Id { get; set; }
    public int TotalWeight { get; set; }
    public ICollection<Question> Questions { get; set; }
    public Suggestion Suggestion { get; set; }
    // public long SuggestionId { get; set; }

    public Quiz()
    {
    }
    
    public Quiz(long id, int totalWeight, List<Question> questions, Suggestion suggestion)
    {
        Id = id;
        TotalWeight = totalWeight;
        Questions = questions;
        Suggestion = suggestion;
    }
}