using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.suggestion;

public class Suggestion
{
    public long Id { get; set; }
    public string Links { get; set; }
    public string Text { get; set; }
    public Admin Admin { get; set; }
    public Quiz Quiz { get; set; }
    // public long QuizId { get; set; }
}