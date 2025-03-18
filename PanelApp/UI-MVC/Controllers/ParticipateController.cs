using Microsoft.AspNetCore.Mvc;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

public class ParticipateController : Controller
{
    [HttpGet]
    public IActionResult Index(string code)
    {
        // Verify the code (add your verification logic here)
        // if (string.IsNullOrEmpty(code) || !VerifyCode(code))
        // {
        //     return BadRequest("Invalid code.");
        // }

        // Pass the code to the view
        // ViewBag.Code = code;
        return View();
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

    private bool VerifyCode(string code)
    {
        // Add your code verification logic here
        return true; // Placeholder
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