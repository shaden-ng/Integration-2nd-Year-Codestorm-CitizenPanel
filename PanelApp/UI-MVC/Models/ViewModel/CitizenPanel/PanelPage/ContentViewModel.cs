using PanelApp.BL.Domain.Util;

namespace PanelApp.UI.Web.Models.ViewModel.CitizenPanel.PanelPage;

public class ContentViewModel
{
    public long Id { get; set; }
    public InformationType Type { get; set; }
    public string Data { get; set; } 
    public IFormFile File { get; set; }
    public bool IsDeleted { get; set; }
    public VisibilityType Visibility { get; set; }
}