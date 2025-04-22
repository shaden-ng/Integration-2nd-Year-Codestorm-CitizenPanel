using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.panelManager;

namespace PanelApp.UI.Web.Controllers;

public class PanelController: Controller
{
    private readonly IPanelManager _panelManager;
    private readonly UserManager<IdentityUser> _userManager;

    public PanelController(IPanelManager panelManager, UserManager<IdentityUser> userManager)
    {
        _panelManager = panelManager;
        _userManager = userManager;
    }
    
    [HttpGet]
    public async Task<IActionResult> OngoingPanels()
    {
        //Fetch the logged-in user
        var loggedInUser = await _userManager.GetUserAsync(User);

        if (loggedInUser != null && User.IsInRole("organization"))
        {
            //Filter panels for the logged-in organization
            var panels = _panelManager.GetPanelsWithPanelPageByOrganization(loggedInUser.Email);
            return View(panels);
        }
        // If not an organization, fetch all panels or handle accordingly
        var allPanels = _panelManager.GetAllPanelsWithPanelPage();
        return View(allPanels);
    }

    [HttpGet]
    public IActionResult AboutPanels()
    {
        return View();
    }
    
    public IActionResult Process()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult TestPanel()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult Participate()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult EndedPanels()
    {
        return View();
    }
}


