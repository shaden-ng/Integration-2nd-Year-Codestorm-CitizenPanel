using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.HomePage;
using PanelApp.BL.HomePageManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

[Authorize(Roles = "admin")]
public class HomePageAdminController : Controller
{
    private readonly IHomePageManager _homePageManager;
    
    public HomePageAdminController(IHomePageManager homePageManager)
    {
        _homePageManager = homePageManager;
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
            TempData["SuccessMessage"] = "Section updated successfully!";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
    
        return RedirectToAction("Edit");
    }
    
}