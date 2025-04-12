using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL;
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
    public IActionResult OngoingPanels()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult EndedPanels()
    {
        return View();
    }
}


