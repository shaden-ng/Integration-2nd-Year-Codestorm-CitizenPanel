// using Microsoft.AspNetCore.Mvc;
// using PanelApp.BL.InvitationManager;
// using PanelApp.BL.panelManager;
// using PanelApp.UI.Web.Models;
//
// namespace PanelApp.UI.Web.Controllers;
//
// public class QuestionController : Controller
// {
//     private readonly IPanelManager _panelManager;
//     private readonly IInvitationManager _invitationManager;
//     
//     public QuestionController(IPanelManager panelManager, IInvitationManager invitationManager)
//     {
//         _panelManager = panelManager;
//         _invitationManager = invitationManager;
//     }
//     
//     [HttpGet("{securityCode}")]
//     public IActionResult Index(string securityCode)
//     {
//         // // Get invitation by securityCode
//         // var invitation = _invitationManager.GetInvitationWithCandidateBySecurityCode(securityCode);
//         //
//         // if (invitation == null)
//         // {
//         //     return NotFound("Invitation not found.");
//         // }
//         //
//         // // Get panel from invitation
//         // var panel = _panelManager.GetPanel(invitation.PanelId);
//         //
//         // //You will need to create this Viewmodel 
//         // var model = new QuestionViewModel
//         // {
//         //     SecurityCode = securityCode,
//         //     PanelId = panel.Id,
//         //     PanelName = panel.Name,
//         //     Questions = panel.Questions.ToList()
//         // };
//         // return View(model);
//         return View();
//     }
//     
//     // [HttpPost]
//     // public IActionResult SubmitAnswers(QuestionViewModel model)
//     // {
//     //     if (!ModelState.IsValid)
//     //     {
//     //         return View("Index", model);
//     //     }
//     //
//     //     // Process answers and save to database
//     //     // You'll need to implement this part
//     //         
//     //     return RedirectToAction("Completed");
//     // }
//     //
//     // public IActionResult Completed()
//     // {
//     //     return View();
//     // }
// }