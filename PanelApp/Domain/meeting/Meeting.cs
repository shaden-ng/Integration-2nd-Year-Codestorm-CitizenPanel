using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.meeting;

public class Meeting
{
    public long Id { get; set; }
    //public Appointment Appointment { get; set; }
    //public Timeline Timeline { get; set; }
    //public ICollection<Recommendation> Recommendations { get; set; }
    //public Report Report { get; set; }
    public String Summary { get; set; } = "Summary has not yet been made.";
    //public long ReportId { get; set; }
    public Panel Panel { get; set; }
    // public long TimelineId { get; set; }
}