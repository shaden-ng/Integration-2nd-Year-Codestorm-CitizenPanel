using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PanelApp.BL;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class MyPanelsController : ControllerBase
{
    private readonly GeoDataService _geoDataService;
    
    public MyPanelsController(GeoDataService geoDataService)
    {
        _geoDataService = geoDataService;
    }

    [HttpGet]
    public async Task<IActionResult> GetSubmunicipalities(string municipalityCode)
    {
        if (municipalityCode.IsNullOrEmpty())
        {
            return BadRequest("Missing code");
        }
        var subs = await _geoDataService.GetSubmunicipalities(municipalityCode);
        if (subs.IsNullOrEmpty())
        {
            return NotFound();
        }

        return Ok(subs);
    }

}