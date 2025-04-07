using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.Domain.user;
using PanelApp.BL.userManager;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class UsersController: ControllerBase
{
    private readonly IUserManager _userManager;

    public UsersController(IUserManager userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public IActionResult GetCandidates()
    {
        var candidates = _userManager.GetAllCandidates()
            .Select(candidate => new
            {
                candidate.Id, 
                Name = candidate.Name.ToString()
            });
        return Ok(candidates);
    }
}