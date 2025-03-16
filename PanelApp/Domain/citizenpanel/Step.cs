using PanelApp.BL.Domain.meeting;

namespace PanelApp.BL.Domain.citizenpanel;

public class Step
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime Date { get; set; }
    public ICollection<Recommendation> Recommendations { get; set; }
    public ICollection<Report> Reports { get; set; }
    public Timeline Timeline { get; set; }
}