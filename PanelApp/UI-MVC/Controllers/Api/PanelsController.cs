using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.panelManager;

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
    
}