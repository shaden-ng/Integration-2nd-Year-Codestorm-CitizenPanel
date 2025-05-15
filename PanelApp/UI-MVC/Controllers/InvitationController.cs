using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.PanelManager;

namespace PanelApp.UI.Web.Controllers;


[Route("Panel/{panelId}/")]
public class InvitationController : Controller
{
    private readonly IPanelManager _panelManager;
    
    public InvitationController(IPanelManager panelManager)
    {
        _panelManager = panelManager;
    }
    
    [HttpGet("SendInvitations")]
    [Authorize]
    public IActionResult AddInvitation(long panelId)
    {
        return View();
    }
}