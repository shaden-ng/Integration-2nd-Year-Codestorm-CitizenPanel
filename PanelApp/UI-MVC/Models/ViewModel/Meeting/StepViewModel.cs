using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Util;

namespace PanelApp.UI.Web.Models.ViewModel.Meeting;

public class StepViewModel
{
    public long Id { get; set; }
    public long TimelineId { get; set; }
    
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Title { get; set; }
    public string Description { get; set; }
    public PeriodTimeline Period { get; set; }
    public ICollection<long> Recommendations { get; set; } 
    public ICollection<IFormFile> UploadedFiles { get; set; }
}