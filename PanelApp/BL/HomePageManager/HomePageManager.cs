using Microsoft.AspNetCore.Http;
using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.Domain.selection;
using PanelApp.DAL.HomePageRepository;

namespace PanelApp.BL.HomePageManager;

public class HomePageManager : IHomePageManager
{
    // List of allowed image extensions
    private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
    // Maximum file size (5MB)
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
        // Validation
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
        
        // Get the existing content
        var existingContent = _homePageRepository.ReadContentById(sectionKey);
        if (existingContent == null)
        {
            throw new KeyNotFoundException($"Content met SectieSleutel '{sectionKey}' niet gevonden.");
        }
        
        // Remove old image if exists
        if (!string.IsNullOrEmpty(existingContent.ImagePath))
        {
            var oldImagePath = Path.Combine(webRootPath, existingContent.ImagePath.TrimStart('/'));
            if (File.Exists(oldImagePath))
            {
                File.Delete(oldImagePath);
            }
        }

        // Create unique filename
        var fileName = $"{sectionKey}_{Guid.NewGuid()}{extension}";
        var imagePath = Path.Combine("images", "homepage", fileName);
        var fullPath = Path.Combine(webRootPath, "images", "homepage");
        
        // Ensure directory exists
        Directory.CreateDirectory(fullPath);
        
        // Save the file
        using (var fileStream = new FileStream(Path.Combine(fullPath, fileName), FileMode.Create))
        {
            await imageFile.CopyToAsync(fileStream);
        }

        // Update path in database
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
        
        // Get the file path
        var imagePath = Path.Combine(webRootPath, existingContent.ImagePath.TrimStart('/'));
        
        // If file exists, move it to archive instead of deleting
        if (File.Exists(imagePath))
        {
            // Create archive directory if it doesn't exist
            string archiveDir = Path.Combine(webRootPath, "images", "archive");
            if (!Directory.Exists(archiveDir))
            {
                Directory.CreateDirectory(archiveDir);
            }
        
            // Get filename and create archive path
            string fileName = Path.GetFileName(imagePath);
            string archivePath = Path.Combine(archiveDir, $"{DateTime.Now:yyyyMMdd_HHmmss}_{fileName}");
        
            // Move file to archive
            File.Copy(imagePath, archivePath, true);
        }
        
        // Update database
        _homePageRepository.UpdateImagePath(sectionKey, null);
        
        return true;
    }
}