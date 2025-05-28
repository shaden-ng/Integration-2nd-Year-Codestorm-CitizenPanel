using Microsoft.AspNetCore.Http;
using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.Domain.Selection;

namespace PanelApp.BL.HomePageManager;

public interface IHomePageManager
{
    public IEnumerable<HomePageContent> GetAllContents();
    public HomePageContent GetContentById(string sectionKey);
    public void UpdateContent(HomePageContent content);
    public Contact GetContactInfo(long id);
    public void AddContact(Contact contact);
    public Task<bool> UpdateSectionImageAsync(string sectionKey, IFormFile imageFile, string webRootPath);
    public bool RemoveSectionImage(string sectionKey, string webRootPath);
}