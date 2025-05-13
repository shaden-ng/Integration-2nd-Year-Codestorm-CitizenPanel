using PanelApp.BL.Domain.HomePage;

namespace PanelApp.BL.HomePageManager;

public interface IHomePageManager
{
    public IEnumerable<HomePageContent> GetAllContents();
    public HomePageContent GetContentById(string sectionKey);
    public void UpdateContent(HomePageContent content);
}