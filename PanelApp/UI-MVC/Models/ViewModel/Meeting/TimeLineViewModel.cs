using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;

namespace PanelApp.UI.Web.Models.ViewModel.Meeting;

public class TimelineViewModel
{
    public long Id { get; set; }
    public long PanelPageId { get; set; }
    
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Title { get; set; }
    public BL.Domain.Meeting.Meeting Meeting { get; set; }
    
    public PanelPage PanelPage { get; set; }
    public List<StepViewModel> Steps { get; set; }
}
