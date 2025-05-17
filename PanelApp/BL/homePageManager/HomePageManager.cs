using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.Domain.selection;
using PanelApp.DAL.HomePageRepository;

namespace PanelApp.BL.HomePageManager;

public class HomePageManager : IHomePageManager
{
    
    private readonly IHomePageRepository _homePageRepository;

    public HomePageManager(IHomePageRepository homePageRepository)
    {
        _homePageRepository = homePageRepository;
    }
    
    public IEnumerable<HomePageContent> GetAllContents()
    {
        return _homePageRepository.ReadAllContents().ToList();
    }

    public HomePageContent GetContentById(string sectionKey)
    {
        return _homePageRepository.ReadContentById(sectionKey);
    }

    public void UpdateContent(HomePageContent content)
    {
        var existingContent = _homePageRepository.ReadContentById(content.SectionKey);
        if (existingContent != null)
        {
            existingContent.SectionTitle = content.SectionTitle;
            existingContent.SectionContent = content.SectionContent;
            _homePageRepository.UpdateContent(existingContent);
        }
        else
        {
            throw new KeyNotFoundException($"Content with SectionKey '{content.SectionKey}' not found.");
        }
    }
    
    public Contact GetContactInfo(long id)
    {
        return _homePageRepository.ReadContact(id);
    }
    
    public void AddContact(Contact contact)
    {
        _homePageRepository.CreateContact(contact);
    }
}