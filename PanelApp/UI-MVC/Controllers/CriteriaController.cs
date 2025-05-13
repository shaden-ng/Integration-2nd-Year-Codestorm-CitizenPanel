using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.PanelManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

[Authorize (Roles = "organization")]
public class CriteriaController : Controller
{
        private readonly ICriteriaManager _criteriaManager;
    private readonly IPanelManager _panelManager;

    public CriteriaController(ICriteriaManager criteriaManager, IPanelManager panelManager)
    {
        _criteriaManager = criteriaManager;
        _panelManager = panelManager;
    }

    /*[HttpGet("Criteria/Add/{panelId}")]
    public IActionResult Add(long panelId)
    {
        ViewBag.panelId = panelId;
        return View();
    }
    
    [HttpPost("Criteria/Add/{panelId}")]
    public IActionResult Add(long panelId, NewPanelCriteriaViewModel newPanelCriteria)
    {
        if (!ModelState.IsValid) //check if the object is not valid using the validation set by validation keywords and costum
        {
            return View();
        }

        // var userId = _criteriaManager.GetUserId(User);
        
        var panel = _panelManager.GetPanel(panelId);
        var addedCriteria = _criteriaManager.AddPanelCriteria(newPanelCriteria.Criterias, newPanelCriteria.Crossed/*, newPanelCriteria.Target);
        return RedirectToAction("Details", "MyPanel", new {id = panel.Id});    
    }*/
}