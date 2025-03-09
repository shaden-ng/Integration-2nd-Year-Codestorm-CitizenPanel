using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.suggestion;

public class Question
{
    public String Description { get; set; }
    public ICollection<AnswerOption> Options { get; set; }
    public String CorrectAnswer { get; set; }
    public Panel Panel { get; set; }
    public Admin Admin { get; set; }
    public Organization Organization { get; set; }
}