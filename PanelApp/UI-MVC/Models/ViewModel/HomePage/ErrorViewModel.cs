namespace PanelApp.UI.Web.Models.ViewModel.HomePage;

public class ErrorViewModel
{
    public string RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}