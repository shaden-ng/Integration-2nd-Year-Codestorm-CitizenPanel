using System.Collections.Generic;

namespace PanelApp.UI.Web.Models;

public class AddPanelPageContentViewModel
{
    public long PanelPageId { get; set; }
    public List<ContentViewModel> Contents { get; set; } = new();
    public List<IFormFile> UploadedFiles { get; set; } = new();
}