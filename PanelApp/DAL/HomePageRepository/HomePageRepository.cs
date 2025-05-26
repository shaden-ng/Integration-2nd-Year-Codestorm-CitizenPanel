using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.Domain.Selection;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.HomePageRepository;

public class HomePageRepository : IHomePageRepository
{
    private readonly PanelAppDbContext _dbContext;
    
    public HomePageRepository(PanelAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public IEnumerable<HomePageContent> ReadAllContents()
    {
        return _dbContext.HomePageContents.ToList();
    }

    public HomePageContent ReadContentById(string sectionKey)
    {
        return _dbContext.HomePageContents
            .SingleOrDefault(c => c.SectionKey == sectionKey);
    }

    public void UpdateContent(HomePageContent content)
    {
        _dbContext.HomePageContents.Update(content);
        _dbContext.SaveChanges();
    }

    public Contact ReadContact(long id)
    {
        return _dbContext.Contacts.SingleOrDefault(c => c.Id == id);
    }
    
    public void CreateContact(Contact contact)
    {
        _dbContext.Contacts.Add(contact);
        _dbContext.SaveChanges();
    }
    
    public void UpdateImagePath(string sectionKey, string imagePath)
    {
        var content = _dbContext.HomePageContents.SingleOrDefault(c => c.SectionKey == sectionKey);
        if (content != null)
        {
            content.ImagePath = imagePath;
            _dbContext.SaveChanges();
        }
    }
}