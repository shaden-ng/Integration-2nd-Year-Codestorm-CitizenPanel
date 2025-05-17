namespace PanelApp.BL.Domain.suggestion;

public class Quiz
{
    public long Id { get; set; }
    public int TotalWeight { get; set; }
    public ICollection<Question> Questions { get; set; }


    public Quiz()
    {
        Questions = new List<Question>();
    }
    
    public Quiz(long id, int totalWeight, List<Question> questions)
    {
        Id = id;
        TotalWeight = totalWeight;
        Questions = questions;
    }
}