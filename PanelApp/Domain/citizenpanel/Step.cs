using PanelApp.BL.Domain.meeting;

namespace PanelApp.BL.Domain.citizenpanel;

public class Step
{
    public int Id { get; set; }
    public String Title { get; set; }
    public String Description { get; set; }
    public DateTime Date { get; set; }
    public ICollection<Recommendation> Recommendations { get; set; }
    public ICollection<Report> Reports { get; set; }
}