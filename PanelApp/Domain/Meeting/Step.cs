using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.meeting;

public class Step
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public PeriodTimeline Period { get; set; }
    public ICollection<Recommendation> Recommendations { get; set; }
    public ICollection<File> Files { get; set; }
    public Timeline Timeline { get; set; }
}