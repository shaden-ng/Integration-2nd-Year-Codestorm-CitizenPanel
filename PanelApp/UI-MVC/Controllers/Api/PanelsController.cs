using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.user;
using PanelApp.BL.LotteryManager;
using PanelApp.BL.PanelManager;
using PanelApp.BL.UserManager;
using PanelApp.UI.Web.Models.Dto;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class PanelsController : ControllerBase
{
    
    private readonly IPanelManager _panelManager;
    private readonly IUserManager _userManager;
    private readonly ILotteryManager _lotteryManager;

    public PanelsController(IPanelManager panelManager, IUserManager userManager, ILotteryManager lotteryManager)
    {
        _panelManager = panelManager;
        _userManager = userManager;
        _lotteryManager = lotteryManager;
    }

    [HttpGet]
    public IActionResult GetPanels()
    {
        var panels = _panelManager.GetAllPanelsWithPanelPage()
            .Select(panel => new { panel.Id, panel.Name });
        return Ok(panels);
    }

    [HttpPost("Draw")]
    public IActionResult DrawPanelmembersFromReservees(long panelId)
    {
        var panel = _panelManager.GetPanelWithPanelCriteriaAndCharacteristicsAndReserveesWithCharacteristics(panelId);
        var panelMembers = _lotteryManager.DrawCandidatesFromPanel(panel);
        var returnList = new List<PanelMemberDto>();
        foreach(var candidate in panelMembers)
        {
            var member = _userManager.AddPanelMember(candidate,panel);
            panel.MembersList.Add(member);
            _panelManager.UpdatePanel(panel);
            var memberDto = new PanelMemberDto();
            memberDto.Name = member.Candidate.Name.ToString();
            foreach (var characteristic in member.Candidate.Characteristics)
            {
                memberDto.Characteristics.Add(characteristic.CharacteristicValue);
            }
            returnList.Add(memberDto);
        }
        return Ok(returnList);
    }
}