using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL;
using PanelApp.BL.emailmanager;
using PanelApp.BL.homePageManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

public class HomeController : Controller
{
    private readonly IHomePageManager _homePageManager;
    private readonly ILogger<HomeController> _logger;
    private readonly IEmailManager _emailManager;
    
    public HomeController(IHomePageManager homePageManager, ILogger<HomeController> logger, IEmailManager emailManager)
    {
        _homePageManager = homePageManager;
        _logger = logger;
        _emailManager = emailManager;
    }

    public IActionResult Index()
    {
        var content = _homePageManager.GetAllContents();
        return View(content);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Faq()
    {
        return View();
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    [HttpGet]
    public IActionResult Contact() 
    { 
        return View();
    }
    
    [HttpPost] 
    public IActionResult Contact(ContactViewModel contactVM)
    { 
        if (ModelState.IsValid) 
        { 
            // Send an email or save the message in a table...
            // Redirect to a page that says "Thanks for contacting us!"...
            return RedirectToAction("Index"); 
        } 
        return View();
    }
}