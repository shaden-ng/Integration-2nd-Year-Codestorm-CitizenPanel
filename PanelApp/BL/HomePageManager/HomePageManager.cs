using Microsoft.AspNetCore.Http;
using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.Domain.Selection;
using PanelApp.DAL.HomePageRepository;

namespace PanelApp.BL.HomePageManager;

public class HomePageManager : IHomePageManager
{
    private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
    private const int MaxFileSize = 5 * 1024 * 1024; 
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
    
        public async Task<bool> UpdateSectionImageAsync(string sectionKey, IFormFile imageFile, string webRootPath)
    {
        if (imageFile == null || imageFile.Length == 0)
        {
            throw new ArgumentException("Geen afbeelding geupload.");
        }
        
        if (imageFile.Length > MaxFileSize)
        {
            throw new ArgumentException("Bestandsgrootte mag niet groter zijn dan 5MB.");
        }

        var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
        if (!_allowedExtensions.Contains(extension))
        {
            throw new ArgumentException("Alleen .jpg, .jpeg, .png en .gif bestanden zijn toegestaan.");
        }
        
        var existingContent = _homePageRepository.ReadContentById(sectionKey);
        if (existingContent == null)
        {
            throw new KeyNotFoundException($"Content met SectieSleutel '{sectionKey}' niet gevonden.");
        }

        if (!string.IsNullOrEmpty(existingContent.ImagePath))
        {
            var oldImagePath = Path.Combine(webRootPath, existingContent.ImagePath.TrimStart('/'));
            if (File.Exists(oldImagePath))
            {
                File.Delete(oldImagePath);
            }
        }
        
        var fileName = $"{sectionKey}_{Guid.NewGuid()}{extension}";
        var imagePath = Path.Combine("images", "homepage", fileName);
        var fullPath = Path.Combine(webRootPath, "images", "homepage");

        Directory.CreateDirectory(fullPath);
        
        using (var fileStream = new FileStream(Path.Combine(fullPath, fileName), FileMode.Create))
        {
            await imageFile.CopyToAsync(fileStream);
        }
        
        _homePageRepository.UpdateImagePath(sectionKey, $"/images/homepage/{fileName}");
        
        return true;
    }
    
    public bool RemoveSectionImage(string sectionKey, string webRootPath)
    {
        var existingContent = _homePageRepository.ReadContentById(sectionKey);
        if (existingContent == null || string.IsNullOrEmpty(existingContent.ImagePath))
        {
            return false;
        }

        var imagePath = Path.Combine(webRootPath, existingContent.ImagePath.TrimStart('/'));
        
        if (File.Exists(imagePath))
        {
            string archiveDir = Path.Combine(webRootPath, "images", "archive");
            if (!Directory.Exists(archiveDir))
            {
                Directory.CreateDirectory(archiveDir);
            }

            string fileName = Path.GetFileName(imagePath);
            string archivePath = Path.Combine(archiveDir, $"{DateTime.Now:yyyyMMdd_HHmmss}_{fileName}");

            File.Copy(imagePath, archivePath, true);
        }
        
        _homePageRepository.UpdateImagePath(sectionKey, null);
        
        return true;
    }
}