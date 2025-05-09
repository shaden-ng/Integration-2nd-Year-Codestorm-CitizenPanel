using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.suggestion;

public class Question
{
    public long Id { get; set; }
    public string Description { get; set; }
    public ICollection<AnswerOption> Options { get; set; }
    public string CorrectAnswer { get; set; }
    public Panel Panel { get; set; }
    public Admin Admin { get; set; }
    public Quiz Quiz { get; set; }

    public Question()
    {
        Options = new List<AnswerOption>();
    }
    
    public Question(int id, Panel panel, Admin admin, Quiz quiz)
    {
        Id = id;
        Panel = panel;
        Admin = admin;
        Quiz = quiz;
        Options = new List<AnswerOption>();
    }
}