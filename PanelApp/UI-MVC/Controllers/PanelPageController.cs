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
    private ILogger<PanelPageController> _logger;
    
    public PanelPageController(IMeetingManager meetingManager, IPanelManager panelManager, ILogger<PanelPageController> logger)
    {
        _meetingManager = meetingManager;
        _panelManager = panelManager;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index(long panelId)
    {
        ViewBag.PanelId = panelId;
        var panel = _panelManager.GetPanelByIdWithPanelPage(panelId);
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
    public IActionResult AddPanelPageWithRecommendation(long panelId)
    {
        ViewBag.PanelId = panelId;
        return View(new NewPanelPageViewModel { PanelId = panelId });
    }
    
    [Authorize(Roles = "organization")]
    [HttpGet]
    public IActionResult AddPanelPage(long panelId)
    {
        var panel = _panelManager.GetPanelById(panelId);
        if (panel == null)
        {
            return NotFound();
        }
        ViewBag.PanelId = panelId;
        return View(panel);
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
        _logger.LogInformation("Adding new panel page with recommendation");
        if (!ModelState.IsValid)
        {
            return View(panelPage);
        }
        
        _logger.LogInformation($"PanelId: {panelPage.PanelId}, Title: {panelPage.Title}");

        // ViewBag.PanelId = panelId;
        var createdPanelPage = _meetingManager.AddPanelPage(panelPage.Title, panelPage.Description, panelPage.Status, panelPage.PanelId, new List<Recommendation>());

        if (panelPage.Recommendations != null)
        {
            foreach (var rec in panelPage.Recommendations)
            {
                _logger.LogInformation($"Adding recommendation: {rec.Title}");
                var recommendation = _meetingManager.AddRecommendation(rec.Title, rec.Description, Status.OPEN, new List<Vote>(), createdPanelPage);
                createdPanelPage.Recommendations.Add(recommendation);
            }
        }

        return RedirectToAction("PanelPage", new { id = createdPanelPage.Id });
    }
}