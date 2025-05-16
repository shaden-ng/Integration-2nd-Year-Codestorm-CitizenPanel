using PanelApp.BL.Domain.user;
using System.Collections.Generic;

namespace PanelApp.BL.Domain.suggestion;

public class Suggestion
{
    public long Id { get; set; }
    public Admin Admin { get; set; }
    public Quiz Quiz { get; set; }
    public string SuggestedProcess { get; set; }
    public string SuggestedPolicy { get; set; }
    public double MinAverageWeight { get; set; }
    public decimal Budget { get; set; }
    public ICollection<Policy> Policies { get; set; } = new List<Policy>();
    public ICollection<ProcessPhase> ProcessPhases { get; set; } = new List<ProcessPhase>();

    public Suggestion()
    {
    }

    public Suggestion(long id, Admin admin, Quiz quiz, string suggestedProcess, decimal budget)
    {
        Id = id;
        Admin = admin;
        Quiz = quiz;
        SuggestedProcess = suggestedProcess;
        Budget = budget;
        Policies = new List<Policy>();
    }
}