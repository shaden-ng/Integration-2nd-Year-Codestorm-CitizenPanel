using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.Domain.selection;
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
            .FirstOrDefault(c => c.SectionKey == sectionKey);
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
}