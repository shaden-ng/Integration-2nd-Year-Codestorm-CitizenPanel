using PanelApp.BL.Domain.HomePage;

namespace PanelApp.UI.Web.Models;

public class EditHomeContentViewModel
{
    public List<HomePageContent> HomePageContents { get; set; } = new List<HomePageContent>();
}