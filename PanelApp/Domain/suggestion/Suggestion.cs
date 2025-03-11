using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.suggestion;

public class Suggestion
{
    public string Links { get; set; }
    public Admin Admin { get; set; }
    public Quiz Quiz { get; set; }
}