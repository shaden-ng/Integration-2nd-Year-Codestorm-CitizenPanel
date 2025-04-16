using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScottPlot;
using ScottPlot.Hatches;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("/api/[controller]")]
[ApiController]
public class EditPanelsController : ControllerBase
{
    // [Authorize(Roles = "organization")]
    // [HttpGet]
    // public IActionResult LegePie()
    // {
    //     var plot = new Plot();
    //     
    //     var pie = plot.Add.Pie([1]);
    //
    //     pie.Slices[0].Label = "Geen data";
    //     pie.Slices[0].Fill.Color = Colors.Gray;
    //     pie.Slices[0].Fill.Hatch = new Striped();
    //     pie.Slices[0].Fill.HatchColor = Colors.Gray.Lighten(0.3);
    //
    //     plot.Axes.Frameless();
    //     plot.HideGrid();
    //     
    // }
    
    // [Authorize(Roles = "admin")]
    // [HttpPost]
    // public async Task<IActionResult> CreateInvitation(NewInvitationDto newInvitationDto)
    // {
    //     // Add new Invitation using data from body
    //     var createdInvitation = _invitationManager.AddInvitation(newInvitationDto.CandidateId,
    //         newInvitationDto.PanelId, newInvitationDto.Period.StartDate, newInvitationDto.Period.EndDate, newInvitationDto.Status);
    //         
    //     string recipientEmail1 = "partybeast690@gmail.com";
    //     string recipientEmail2 = "ka.leung@student.kdg.be";
    //     await _emailManager.SendEmail(recipientEmail2, createdInvitation);
    //
    //     return CreatedAtAction("GetOneInvitation"
    //         , new InvitationDto 
    //         {
    //             Id = createdInvitation.Id,
    //             SecurityCode = createdInvitation.SecurityCode,
    //             Url = createdInvitation.Url,
    //             Status = createdInvitation.Status.ToString(),
    //             QrCode = createdInvitation.QrCode
    //         });
    // }
}