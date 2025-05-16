using PanelApp.BL.Domain.HomePage;

namespace PanelApp.DAL.HomePageRepository;

public interface IHomePageRepository
{
    public IEnumerable<HomePageContent> ReadAllContents();
    public HomePageContent ReadContentById(string sectionKey);
    public void UpdateContent(HomePageContent content);
    public void UpdateImagePath(string sectionKey, string imagePath);
}