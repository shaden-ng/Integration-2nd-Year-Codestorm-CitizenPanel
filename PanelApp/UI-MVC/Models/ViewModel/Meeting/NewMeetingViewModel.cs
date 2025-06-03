using PanelApp.BL.Domain.CitizenPanel;

namespace PanelApp.UI.Web.Models.ViewModel.Meeting;

public class NewMeetingViewModel
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public String Summary { get; set; }
    public PanelPage PanelPage { get; set; }
    public DateTime MeetingDate { get; set; }
    public ICollection<IFormFile> Files { get; set; }
}