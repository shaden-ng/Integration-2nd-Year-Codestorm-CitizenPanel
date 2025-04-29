using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.panelManager;
using PanelApp.UI.Web.Identities;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class PanelsController : ControllerBase
{
    private readonly IPanelManager _panelManager;

    public PanelsController(IPanelManager panelManager)
    {
        _panelManager = panelManager;
    }

    [HttpGet]
    public IActionResult GetPanels()
    {
        var panels = _panelManager.GetAllPanelsWithPanelPage()
            .Select(panel => new { panel.Id, panel.Name });
        return Ok(panels);
    }
    
    // [HttpGet]
    // public IActionResult GetPanels()
    // {
    //     var tenantId = _tenantProvider.GetTenantId();
    //     if (string.IsNullOrEmpty(tenantId))
    //     {
    //         return Unauthorized("TenantId not found.");
    //     }
    //
    //     var panels = _panelManager.GetAllPanelsWithPanelPage()
    //         .Where(panel => panel.TenantId == tenantId)
    //         .Select(panel => new
    //         {
    //             panel.Id,
    //             panel.Name
    //         });
    //
    //     return Ok(panels);
    // }
}
