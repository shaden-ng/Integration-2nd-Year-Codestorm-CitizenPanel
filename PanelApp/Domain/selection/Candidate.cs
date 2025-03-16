using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Candidate
{
    public long Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public Gender Gender { get; set; }
    public string Location { get; set; }
    public Invitation Invitation { get; set; }
    public long InvitationId { get; set; }
}