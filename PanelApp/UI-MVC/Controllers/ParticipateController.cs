using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.panelManager;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.userManager;
using PanelApp.UI.Web.Models;

namespace PanelApp.UI.Web.Controllers;

public class ParticipateController : Controller
{
    
    private readonly IPanelManager _panelManager;
    private readonly IUserManager _userManager;
    private readonly UserManager<IdentityUser> _identityUser;
    private readonly IInvitationManager _invitationManager;

    public ParticipateController(IInvitationManager invitationManager, IPanelManager panelManager, IUserManager userManager, UserManager<IdentityUser> user)
    {
        _invitationManager = invitationManager;
        _panelManager = panelManager;
        _userManager = userManager;
        _identityUser = user;
    }
    
    public IActionResult Index()
    {
        return View();
    }
    
    public IActionResult AcceptedByUser(long id)
    {
        var panelMember = _userManager.GetCandidateById(id);
        return View(panelMember);   
    }
    
    public IActionResult RejectedByUser()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult SubmitParticipation(ParticipateViewModel model)
    {
        var invitation = _invitationManager.GetInvitationBySecurityCode(model.SecurityCode);
        _invitationManager.CloseInvitation(invitation);
        if (model.WantsToParticipate)
        {
            var panelMember = _userManager.GetCandidateById(invitation.Candidate.Id); //TODO kan zn null
            
            return View("AcceptedByUser", panelMember);
        }
        else
        {
            return View("RejectedByUser");
        }
    }

    
    [HttpPost]
    public IActionResult ConfirmParticipation(long id)
    {
            var candidate = _userManager.AddCandidate(id);
            return View("ConfirmParticipation", candidate);
    }

    [HttpPost]
    public IActionResult VerifySecurityCode(string securityCode)
    {
        if (_invitationManager.VerifyCode(securityCode))
        {
            return RedirectToAction("Index", new { code = securityCode });
        }

        ModelState.AddModelError("", "Invalid security code.");
        return View("SecurityCheck");
    }

    [HttpGet]
    public IActionResult Index(string code)
    {
        // Verify the code (add your verification logic here)
        // if (string.IsNullOrEmpty(code) || !VerifyCode(code))
        // {
        //     return BadRequest("Invalid code.");
        // }
        if (string.IsNullOrEmpty(code) || !_invitationManager.VerifyCode(code))
        {
            return BadRequest("Invalid code.");
        }

        // Pass the code to the view
        // ViewBag.Code = code;
        ViewBag.Code = code;
        return View();
    }

    [HttpGet]
    public IActionResult SecurityCheck()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult CandidateInfo()
    {
        var candidate = _userManager.GetAllCandidatesWithName();
        return View(candidate);
    }
    
    
    // [HttpPost]
    // public IActionResult SubmitParticipation(ParticipationFormModel model)
    // {
    //     if (ModelState.IsValid)
    //     {
    //         // Save the data to the database (add your save logic here)
    //         SaveParticipationData(model);
    //         return RedirectToAction("ThankYou");
    //     }
    //     return View("Index", model);
    // }
    //
    // private bool VerifyCode(string code)
    // {
    //     // Add your code verification logic here
    //     return true; // Placeholder
    // }
    //
    // private void SaveParticipationData(ParticipationFormModel model)
    // {
    //     // Add your data saving logic here
    // }
    //
    // public IActionResult ThankYou()
    // {
    //     return View();
    // }
}
