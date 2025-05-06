using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.suggestion;

public class Suggestion
{
    public long Id { get; set; }
    public string Links { get; set; }
    public Admin Admin { get; set; }
    public Quiz Quiz { get; set; }
    public string SuggestedProcess { get; set; }
    public string SuggestedPolicy { get; set; }
    public double MinAverageWeight { get; set; }
    public decimal Budget { get; set; }

    public Suggestion()
    {
    }

    public Suggestion(long id, string links, Admin admin, Quiz quiz, string suggestedProcess, decimal budget)
    {
        Id = id;
        Links = links;
        Admin = admin;
        Quiz = quiz;
        SuggestedProcess = suggestedProcess;
        Budget = budget;
    }
}