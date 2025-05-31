using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.HomePageManager;
using PanelApp.UI.Web.Models;
using PanelApp.UI.Web.Models.ViewModel.HomePage;

namespace PanelApp.UI.Web.Controllers.HomePage;

[Authorize(Roles = "admin")]
public class HomePageAdminController : Controller
{
    private readonly IHomePageManager _homePageManager;
    private readonly IWebHostEnvironment _webHostEnvironment;
    
    public HomePageAdminController(IHomePageManager homePageManager, IWebHostEnvironment webHostEnvironment)
    {
        _homePageManager = homePageManager;
        _webHostEnvironment = webHostEnvironment;
    }
    
    [HttpGet]
    public IActionResult Edit()
    {
        var contents = _homePageManager.GetAllContents().ToList();
        var viewModel = new EditHomeContentViewModel
        {
            HomePageContents = contents
        };
        return View(viewModel);
    }
    
    [HttpPost]
    public IActionResult Edit(HomePageContent updatedContent)
    {
        if (!ModelState.IsValid)
        {
            var contents = _homePageManager.GetAllContents().ToList();
            var viewModel = new EditHomeContentViewModel
            {
                HomePageContents = contents
            };
            return View(viewModel);
        }
        try
        {
            _homePageManager.UpdateContent(updatedContent); // Update only the modified section
            TempData["SuccessMessage"] = "Sectie succesvol bijgewerkt!";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
    
        return RedirectToAction("Edit");
    }
    
    [HttpPost]
    public async Task<IActionResult> UploadImage(string sectionKey, IFormFile imageFile)
    {
        if (string.IsNullOrEmpty(sectionKey))
        {
            TempData["ErrorMessage"] = "Geen sectie opgegeven voor de afbeelding.";
            return RedirectToAction("Edit");
        }

        try
        {
            var result = await _homePageManager.UpdateSectionImageAsync(
                sectionKey, 
                imageFile, 
                _webHostEnvironment.WebRootPath
            );
            
            TempData["SuccessMessage"] = "Afbeelding succesvol geüpload!";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction("Edit");
    }
    
    [HttpPost]
    public IActionResult RemoveImage(string sectionKey)
    {
        if (string.IsNullOrEmpty(sectionKey))
        {
            TempData["ErrorMessage"] = "Geen sectie opgegeven om afbeelding te verwijderen.";
            return RedirectToAction("Edit");
        }

        try
        {
            // Get content first to save the image path
            var result = _homePageManager.RemoveSectionImage(sectionKey, _webHostEnvironment.WebRootPath);
            if (result)
            {
                TempData["SuccessMessage"] = "Afbeelding succesvol verwijderd!";
            }
            else
            {
                TempData["ErrorMessage"] = "Geen afbeelding gevonden om te verwijderen.";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction("Edit");
    }
}