using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;
using PanelApp.BL.meetingManager;
using PanelApp.BL.panelManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

public class PanelPageController : Controller
{
    private readonly IMeetingManager _meetingManager;
    private readonly IPanelManager _panelManager;
    
    public PanelPageController(IMeetingManager meetingManager, IPanelManager panelManager)
    {
        _meetingManager = meetingManager;
        _panelManager = panelManager;
    }

    [HttpGet]
    public IActionResult Index(long panelId)
    {
        ViewBag.PanelId = panelId;
        var panel = _panelManager.GetPanelById(panelId);
        if (panel == null)
        {
            return NotFound();
        }

        var panelPage = panel.PanelPage;
        if (panelPage == null)
        {
            return NotFound();
        }
        return View(panelPage);
    }

    [HttpGet]
    public IActionResult AddPanelPageWithRecommendation()
    {
        return View();
    }
    
    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult AddPanelPage()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult PanelPage(long id)
    {
        var panelPage = _meetingManager.GetPanelPageWithRecommendationById(id);
        return View(panelPage);
    }

    [Authorize(Roles = "organization")]
    [HttpPost]
    public IActionResult AddPanelPageWithRecommendation(NewPanelPageViewModel panelPage)
    {
        if (!ModelState.IsValid)
        {
            return View();
        }

        var createdPanelPage = _meetingManager.AddPanelPage(panelPage.Title, panelPage.Description, panelPage.Status, new List<Recommendation>());

        if (panelPage.Recommendations != null)
        {
            foreach (var rec in panelPage.Recommendations)
            {
                var recommendation = _meetingManager.AddRecommendation(rec.Title, rec.Description, Status.OPEN, new List<Vote>(), createdPanelPage);
                createdPanelPage.Recommendations.Add(recommendation);
            }
        }

        return RedirectToAction("PanelPage", new { id = createdPanelPage.Id });
    }
}