using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.Meeting;

public class Step
{
    public long Id { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Title { get; set; }
    public string Description { get; set; }
    public PeriodTimeline Period { get; set; }
    public ICollection<Recommendation> Recommendations { get; set; }
    public ICollection<File> Files { get; set; }
    public Timeline Timeline { get; set; }
}