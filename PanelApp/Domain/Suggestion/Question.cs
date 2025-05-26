using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.Domain.User;

namespace PanelApp.BL.Domain.Suggestion;

public class Question
{    public long Id { get; set; }
    public string Description { get; set; }
    public ICollection<AnswerOption> Options { get; set; }
    public Quiz Quiz { get; set; }
    public long QuizId { get; set; }

    public Question()
    {
        Options = new List<AnswerOption>();
    }
    
    public Question(int id, Quiz quiz)
    {
        Id = id;
        Quiz = quiz;
        Options = new List<AnswerOption>();
    }
}