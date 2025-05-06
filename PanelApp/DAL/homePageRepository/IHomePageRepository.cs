using PanelApp.BL.Domain.HomePage;

namespace PanelApp.DAL.homePageRepository;

public interface IHomePageRepository
{
    IEnumerable<HomePageContent> ReadAllContents();

    HomePageContent ReadContentById(string sectionKey);

    void UpdateContent(HomePageContent content);
}