namespace PanelApp.UI.Web.Models.ViewModel.CitizenPanel.PanelPage;

public class AddPanelPageContentViewModel
{
    public long PanelPageId { get; set; }
    public List<ContentViewModel> Contents { get; set; } = new();
    public List<IFormFile> UploadedFiles { get; set; } = new();
}