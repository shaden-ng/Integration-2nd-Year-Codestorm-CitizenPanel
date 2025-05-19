using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.PanelManager;

namespace PanelApp.UI.Web.Controllers;

public class ResultPanelController : Controller
{
    private readonly IPanelManager _panelManager;

    public ResultPanelController(IPanelManager panelManager)
    {
        _panelManager = panelManager;
    }
    
    [HttpGet]
    public IActionResult ResultOverview()
    {
        var panels = _panelManager.GetAllPanelsWithPanelPage();
        return View(panels);
    }

    [HttpGet]
    public IActionResult Result(long id)
    {
        var panel = _panelManager.GetPanelWithPanelPageAndRecommendationsAndVoteOptionsAndVotes(id);
        return View(panel);
    }
}