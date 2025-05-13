using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
using PanelApp.BL.PanelManager;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.UserManager;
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
    
    public IActionResult AcceptedByUser(long id, string securityCode)
    {
        ViewBag.Code = securityCode;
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
        var invitation = _invitationManager.GetInvitationWithCandidateBySecurityCode(model.SecurityCode);
        _invitationManager.CloseInvitation(invitation);
        if (model.WantsToParticipate)
        {
            var panelMember = _userManager.GetCandidateById(invitation.Candidate.Id); //TODO kan zn null
            
            return RedirectToAction("AcceptedByUser", new { id = panelMember.Id, securityCode = model.SecurityCode });
        }
        else
        {
            return View("RejectedByUser");
        }
    }

    
    [HttpPost]
    public IActionResult ConfirmParticipation(Candidate candidate, string securityCode)
    {
        _userManager.UpdateCandidate(candidate, securityCode);
        return View("ConfirmParticipation", candidate);
    }

    [HttpPost]
    public IActionResult VerifySecurityCode(string securityCode)
    {
        if (string.IsNullOrWhiteSpace(securityCode))
            return Error("Please enter a security code.");

        var invitation = _invitationManager.GetInvitationWithCandidateBySecurityCode(securityCode);
        if (invitation == null || !_invitationManager.VerifyCode(securityCode))
            return Error("Invalid security code. Please check and try again.");

        if (invitation.Status == Status.USED)
            return Error("This invitation has already been used.");

        var now = DateTime.UtcNow;
        if (now < invitation.Period.StartDate)
            return Error($"This invitation is not yet valid. It will be active from {invitation.Period.StartDate:dd/MM/yyyy}.");

        if (now > invitation.Period.EndDate)
            return Error($"This invitation has expired since {invitation.Period.EndDate:dd/MM/yyyy}.");

        return RedirectToAction("Index", new { code = securityCode });

        IActionResult Error(string message)
        {
            ModelState.AddModelError("", message);
            return View("SecurityCheck");
        }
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
    
    [HttpGet]
    public IActionResult CandidateInfo()
    {
        var candidate = _userManager.GetAllCandidatesWithName();
        return View(candidate);
    }
}
