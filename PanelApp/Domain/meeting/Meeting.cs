using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.meeting;

public class Meeting
{
    public long Id { get; set; }
    public Appointment Appointment { get; set; }
    public Timeline Timeline { get; set; }
    public ICollection<File> Files { get; set; }
    public Report Report { get; set; }
    // public long ReportId { get; set; }
    // public long TimelineId { get; set; }
}
