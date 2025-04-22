using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.invitationManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

[Authorize (Roles = "organization")]
public class CriteriaController : Controller
{
    private readonly ICriteriaManager _criteriaManager;

    public CriteriaController(ICriteriaManager criteriaManager)
    {
        _criteriaManager = criteriaManager;
    }

    [HttpGet]
    public IActionResult Add()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult Add(NewPanelCriteriaViewModel newPanelCriteria)
    {
        if (!ModelState.IsValid) //check if the object is not valid using the validation set by validation keywords and costum
        {
            return View();
        }

        // var userId = _criteriaManager.GetUserId(User);
        
        var addedCriteria = _criteriaManager.AddPanelCriteria(newPanelCriteria.Criterias, newPanelCriteria.Crossed/*, newPanelCriteria.Target*/);
        //redirect to details page of the added song
        return RedirectToAction("Details", "MyPanel");    
    }
}