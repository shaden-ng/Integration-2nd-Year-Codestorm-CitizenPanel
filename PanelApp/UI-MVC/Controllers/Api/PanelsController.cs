using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.LotteryManager;
using PanelApp.BL.PanelManager;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class PanelsController : ControllerBase
{
    
    private readonly IPanelManager _panelManager;
    private readonly ILotteryManager _lotteryManager;

    public PanelsController(IPanelManager panelManager, ILotteryManager lotteryManager)
    {
        _panelManager = panelManager;
        _lotteryManager = lotteryManager;
    }

    [HttpGet]
    public IActionResult GetPanels()
    {
        var panels = _panelManager.GetAllPanelsWithPanelPage()
            .Select(panel => new { panel.Id, panel.Name });
        return Ok(panels);
    }

    [HttpPut]
    public IActionResult DrawPanelmembersFromReservees(long panelId)
    {
        var panel = _panelManager.GetPanelWithPanelCriteria(panelId);
        var panelMembers = _lotteryManager.DrawCandidatesFromPanel(panel);
        
        foreach(var member in panelMembers)
        {
            
        }

        return Ok();
    }
}