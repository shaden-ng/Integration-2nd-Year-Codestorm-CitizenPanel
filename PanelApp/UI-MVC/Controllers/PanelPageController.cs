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
    public IActionResult AddPanelPageWithRecommendation(NewPanelPageViewModel panelPageViewModel)
    {
        if (!ModelState.IsValid)
            return View(panelPageViewModel);

        var createdPanelPage = _meetingManager.AddPanelPage(panelPageViewModel.Title, panelPageViewModel.Description, 
            panelPageViewModel.Status, new List<Recommendation>()
        );
        
        foreach (var recViewModel in panelPageViewModel.Recommendations)
        {
            var recommendation = _meetingManager.AddRecommendation(recViewModel.Title, recViewModel.Description, Status.OPEN, 
                new List<VoteOption>(), createdPanelPage, recViewModel.SelectedVoteOptionType);

            _meetingManager.AddVoteOption(recommendation.Id);
        }

        return RedirectToAction("PanelPage", new { id = createdPanelPage.Id });
    }
}