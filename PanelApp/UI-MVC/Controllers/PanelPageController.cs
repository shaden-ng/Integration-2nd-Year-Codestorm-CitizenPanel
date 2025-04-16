using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;
using PanelApp.BL.meetingManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

public class PanelPageController : Controller
{
    private readonly IMeetingManager _meetingManager;

    public PanelPageController(IMeetingManager meetingManager)
    {
        _meetingManager = meetingManager;
    }
    
    [HttpGet]
    public IActionResult AddPanelPageWithRecommendation()
    {
        return View();
    }
    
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