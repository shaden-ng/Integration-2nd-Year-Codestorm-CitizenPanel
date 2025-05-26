using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Util;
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
    private readonly ICriteriaManager _criteriaManager;
    
    public ParticipateController(IInvitationManager invitationManager, IPanelManager panelManager,
        IUserManager userManager, UserManager<IdentityUser> user, ICriteriaManager criteriaManager)
    {
        _invitationManager = invitationManager;
        _panelManager = panelManager;
        _userManager = userManager;
        _identityUser = user;
        _criteriaManager = criteriaManager;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult AcceptedByUser(long panelId, long candidateId, string securityCode)
    {
        ViewBag.Code = securityCode; 
        ViewBag.PanelId = panelId;

        // var knownCharacteristics = _criteriaManager.GetKnownCharacterics(candidateId);
        var candidate = _userManager.GetCandidateWithCharacteristics(candidateId);
        
        return View(candidate);
    }

    public IActionResult RejectedByUser()
    {
        return View();
    }

    [HttpPost]
    public IActionResult SubmitParticipation(ParticipateViewModel model)
    {
        var invitation = _invitationManager.GetInvitationWithCandidateAndPanelBySecurityCode(model.SecurityCode);
        _invitationManager.CloseInvitation(invitation);
        if (model.WantsToParticipate)
        {
            var candidate = _userManager.GetCandidate(invitation.Candidate.Id);

            return RedirectToAction("AcceptedByUser",
                new { panelId = invitation.Panel.Id, candidateId = invitation.Candidate.Id, securityCode = model.SecurityCode });
        }
        return View("RejectedByUser");
    }


    [HttpPost]
    public IActionResult ConfirmParticipation(Candidate candidate, string securityCode)
    {
        var formValues = Request.Form;
        // Extract unknown characteristics from the form
        var unknownCharacteristics = new List<CitizenCharacteristic>();
        
        foreach (var key in formValues.Keys)
        {
            if (key.StartsWith("UnknownCharacteristics["))
            {
                var characteristicKey = key.Substring("UnknownCharacteristics[".Length);
                characteristicKey = characteristicKey.TrimEnd(']');

                var value = formValues[key];
                if (!string.IsNullOrWhiteSpace(value))
                {
                    unknownCharacteristics.Add(new CitizenCharacteristic
                    {
                        CharacteristicKey = characteristicKey,
                        CharacteristicValue = value
                    });
                }
            }
        }
        
        // ✅ Voeg dit hier toe vóór je database-update doet
        if (candidate.DateOfBirth.Kind == DateTimeKind.Unspecified)
        {
            candidate.DateOfBirth = DateTime.SpecifyKind(candidate.DateOfBirth, DateTimeKind.Utc);
        }
        
        _userManager.UpdateCandidate(candidate, securityCode);
        _criteriaManager.ChangeCandidateCriteria(candidate.Id, unknownCharacteristics);

        return View("ConfirmParticipation", candidate);
    }

    //TODO verkorten volgens lars commentaar
    [HttpPost("SecurityCheck")]
    public IActionResult VerifySecurityCode(string securityCode)
    {
        if (string.IsNullOrWhiteSpace(securityCode))
            return Error("Please enter a security code.");

        var invitation = _invitationManager.GetInvitationWithCandidateAndPanelBySecurityCode(securityCode);
        if (invitation == null || !_invitationManager.VerifyCode(securityCode))
            return Error("Invalid security code. Please check and try again.");

        if (invitation.Status == Status.USED)
            return Error("This invitation has already been used.");

        var now = DateTime.UtcNow;
        if (now < invitation.Period.StartDate)
            return Error(
                $"This invitation is not yet valid. It will be active from {invitation.Period.StartDate:dd/MM/yyyy}.");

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
        var candidate = _userManager.GetAllCandidatesWithNameAndCharacteristics();
        return View(candidate);
    }
}