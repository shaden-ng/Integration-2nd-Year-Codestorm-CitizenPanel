using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.citizenpanel;

public class PanelPage
{
    public int Id { get; set; }
    public InformationType InformationType { get; set; }
    public String Information { get; set; }
    public Status Status { get; set; }
    public ICollection<Recommendation> Recommendations { get; set; }
    public Report Report { get; set; }
}