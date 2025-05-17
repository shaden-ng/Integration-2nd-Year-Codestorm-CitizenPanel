using Microsoft.AspNetCore.Http;
using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.Domain.selection;

namespace PanelApp.BL.HomePageManager;

public interface IHomePageManager
{
    public IEnumerable<HomePageContent> GetAllContents();
    public HomePageContent GetContentById(string sectionKey);
    public void UpdateContent(HomePageContent content);
    public Contact GetContactInfo(long id);
    public void AddContact(Contact contact);
    // Method to update image for a section, handles validation and file processing
    public Task<bool> UpdateSectionImageAsync(string sectionKey, IFormFile imageFile, string webRootPath);
    
    // Method to remove an image from a section
    public bool RemoveSectionImage(string sectionKey, string webRootPath);

    
}