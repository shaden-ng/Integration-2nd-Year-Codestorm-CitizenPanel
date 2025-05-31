using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.UserManager;
using PanelApp.UI.Web.Models.Dto;
using PanelApp.UI.Web.Models.Dto.User;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class CandidatesController: ControllerBase
{
    private readonly IUserManager _userManager;

    public CandidatesController(IUserManager userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public IActionResult GetCandidates()
    {
        var candidates = _userManager.GetAllCandidates().ToList();
        
        if (!candidates.Any())
        {
            return NoContent();
        }
    
        return Ok(candidates.Select(c => new CandidateDto
        {
            Id = c.Id,
            Name = c.Name
        }));
    }
}