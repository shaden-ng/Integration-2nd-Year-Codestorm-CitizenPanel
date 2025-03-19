using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL;

namespace PanelApp.UI.Web.Controllers.Api;

[ApiController]
[Route("/api/organizations")]
public class OrganizationsController : ControllerBase
{
    private readonly IPanelManager _panelManager;
    private readonly UserManager<IdentityUser> _userManager;
    
    public OrganizationsController(IPanelManager panelManager, UserManager<IdentityUser> userManager)
    {
        _panelManager = panelManager;
        _userManager = userManager;
    }
    
    //TODO: Add get & update functionality.
}