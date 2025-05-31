using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.EmailManager;
using PanelApp.BL.InvitationManager;
using PanelApp.BL.PanelManager;
using PanelApp.UI.Web.Models.Dto;
using PanelApp.UI.Web.Models.Dto.Selection;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("/api/[controller]")]
[ApiController]
[Authorize(Roles = "organization")]
public class InvitationsController : ControllerBase
{
    private readonly IPanelManager _panelManager;

    public InvitationsController(IPanelManager panelManager)
    {
        _panelManager = panelManager;
    }


    [HttpGet("{panelId}/CitizenCharacteristics")]
    public IActionResult GetCitizenCharacteristics(long panelId)
    {
        var characteristics = _panelManager.GetKnownCharacteristicsByPanel(panelId);

        return Ok(characteristics.Select(cc => new CitizenCharacteristicDto
        {
            CharacteristicKey = cc.CharacteristicKey,
            CharacteristicValue = cc.CharacteristicValue
        }));
    }
    
    [HttpGet("{panelId}/UnknownCitizenCharacteristics")]
    public IActionResult GetUnknownCitizenCharacteristics(long panelId)
    {
        var characteristics = _panelManager.GetUnknownCharacteristicsByPanel(panelId);

        return Ok(characteristics.Select(cc => new CitizenCharacteristicDto
        {
            CharacteristicKey = cc.CharacteristicKey,
            CharacteristicValue = cc.CharacteristicValue
        }));
    }
}