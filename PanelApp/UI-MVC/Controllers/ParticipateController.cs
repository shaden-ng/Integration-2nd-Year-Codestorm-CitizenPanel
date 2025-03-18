using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.selectionManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

public class ParticipateController : Controller
{

    private readonly IInvitationManager _invitationManager;
    private readonly ILogger<ParticipateController> _logger;
    
    public ParticipateController(IInvitationManager invitationManager, ILogger<ParticipateController> logger)
    {
        _invitationManager = invitationManager;
        _logger = logger;
    }
    
    
    [HttpGet]
    public IActionResult Index(string code)
    {
        if (string.IsNullOrEmpty(code) || !_invitationManager.VerifyCode(code))
        {
            return BadRequest("Invalid code.");
        }

        // Pass the code to the view
        ViewBag.Code = code;
        return View();
    }
    
    [HttpGet]
    public IActionResult SecurityCheck()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult VerifySecurityCode(string securityCode)
    {
        _logger.LogInformation($"Verifying security code: {securityCode}");
        if (_invitationManager.VerifyCode(securityCode))
        {
            return RedirectToAction("Index", new { code = securityCode });
        }

        ModelState.AddModelError("", "Invalid security code.");
        return View("SecurityCheck");
    }


    [HttpPost]
    public IActionResult SubmitParticipation(ParticipationFormModel model)
    {
        if (ModelState.IsValid)
        {
            // Save the data to the database (add your save logic here)
            //This should navigate to the panel page with questions 
            SaveParticipationData(model);
            return RedirectToAction("SubmitParticipation");
        }
        // Handle successful submission (e.g., save to database)

        return View("Index", model);
    }

    private void SaveParticipationData(ParticipationFormModel model)
    {
        // Add your data saving logic here
    }

    public IActionResult ThankYouModal()
    {
        return View();
    }
    
    public IActionResult SubmitParticipation()
    {
        return View();
    }
}