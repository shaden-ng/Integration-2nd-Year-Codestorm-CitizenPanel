using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;

namespace PanelApp.UI.Web.Models;

public class StepViewModel
{
    public long Id { get; set; }
    public long TimelineId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public PeriodTimeline Period { get; set; }
    public ICollection<long> Recommendations { get; set; } 
    public ICollection<IFormFile> UploadedFiles { get; set; }
}