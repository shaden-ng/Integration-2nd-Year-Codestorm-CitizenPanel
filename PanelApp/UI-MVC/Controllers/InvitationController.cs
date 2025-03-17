using Microsoft.AspNetCore.Mvc;

namespace PanelApp.UI.Web.Controllers;

public class InvitationController : Controller
{
    private readonly ILogger<InvitationController> _logger;

    public InvitationController(ILogger<InvitationController> logger)
    {
        _logger = logger;
    }
    
    [HttpGet]
    public IActionResult CreateInvitation()
    {
        return View();
    }
    
    
}