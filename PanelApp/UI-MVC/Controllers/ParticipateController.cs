using System.ComponentModel.DataAnnotations;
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
                new
                {
                    panelId = invitation.Panel.Id, candidateId = invitation.Candidate.Id,
                    securityCode = model.SecurityCode
                });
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

        _userManager.UpdateCandidate(candidate, securityCode);
        _criteriaManager.ChangeCandidateCriteria(candidate.Id, unknownCharacteristics);

        return View("ConfirmParticipation", candidate);
    }

    [HttpPost("SecurityCheck")]
    public IActionResult VerifySecurityCode(string securityCode)
    {
        if (string.IsNullOrWhiteSpace(securityCode))
        {
            ModelState.AddModelError("", "Voer een geldige beveiligingscode in.");
            return View("SecurityCheck", new SecurityCheckViewModel { SecurityCode = securityCode });
        }
        
        var invitation = _invitationManager.GetInvitationWithCandidateAndPanelBySecurityCode(securityCode);
        if (invitation == null)
        {
            ModelState.AddModelError("", "Geen geldige uitnodiging gevonden voor deze code.");
            return View("SecurityCheck", new SecurityCheckViewModel { SecurityCode = securityCode });
        }

        if (invitation.Status == Status.USED)
        {
            ModelState.AddModelError("", "Deze Invitatie werdt al gebruikt.");
            return View("SecurityCheck", new SecurityCheckViewModel { SecurityCode = securityCode });
        }
        
        var now = DateTime.UtcNow;
        if (now > invitation.Period.EndDate)
        {
            ModelState.AddModelError("", $"Deze Invitatie is verlopen sinds {invitation.Period.EndDate:dd/MM/yyyy}.");
            return View("SecurityCheck", new SecurityCheckViewModel { SecurityCode = securityCode });
        }
        
        if (now < invitation.Period.StartDate)
        {
            ModelState.AddModelError("", $"Deze Invitatie is nog niet geldig. Deze is actief vanaf {invitation.Period.StartDate:dd/MM/yyyy}.");
            return View("SecurityCheck", new SecurityCheckViewModel { SecurityCode = securityCode });
        }

        return RedirectToAction("Index", new { code = securityCode });
    }

    [HttpGet]
    public IActionResult Index(string code)
    {
        //TODO check wa die doen in git
        List<ValidationResult> errors = _invitationManager.VerifyCode(code);

        if (errors.Count > 0)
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