using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.Domain.selection;

namespace PanelApp.DAL.HomePageRepository;

public interface IHomePageRepository
{
    public IEnumerable<HomePageContent> ReadAllContents();
    public HomePageContent ReadContentById(string sectionKey);
    public void UpdateContent(HomePageContent content);
    public Contact ReadContact(long id);
    public void CreateContact(Contact contact);
}