using PanelApp.BL.Domain.HomePage;

namespace PanelApp.BL.homePageManager;

public interface IHomePageManager
{
    IEnumerable<HomePageContent> GetAllContents();

    HomePageContent GetContentById(string sectionKey);

    void UpdateContent(HomePageContent content);
}