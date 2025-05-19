using System.ComponentModel.DataAnnotations.Schema;
using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.meeting;

public class Meeting
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public String Summary { get; set; } = "Summary has not yet been made.";
    public Panel Panel { get; set; }
    public DateTime MeetingDate { get; set; }
    public ICollection<File> Files { get; set; } = new List<File>();
}
