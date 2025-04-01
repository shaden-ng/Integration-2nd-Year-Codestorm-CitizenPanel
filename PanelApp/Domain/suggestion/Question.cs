using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.suggestion;

public class Question
{
    public long Id { get; set; }
    public string Description { get; set; }
    public ICollection<QuestionAnswer> Answers { get; set; }
    public int Weight; //More weight = more important question.
    public Panel Panel { get; set; }
    public Admin Admin { get; set; } //Shouldn't everyone with an admin role be able to edit questions?
    public Quiz Quiz { get; set; }

    public Question()
    {
    }
    
    public Question(int id, Panel panel, Admin admin, Quiz quiz)
    {
        Id = id;
        Panel = panel;
        Admin = admin;
        Quiz = quiz;
    }
}