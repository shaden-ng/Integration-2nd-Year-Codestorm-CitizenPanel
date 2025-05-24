using PanelApp.BL.Domain.Util;

namespace PanelApp.UI.Web.Models;

public class PanelPageItemViewModel
{
    public InformationType InformationType { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Url { get; set; } // For documents, videos, and images
}