using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PanelApp.BL;
using PanelApp.UI.Web.Models.Dto;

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

    [HttpGet("GetSubmunicipalities")]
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
        //convert to DTO for easier json formatting
        var returnedList = subs.Select(t => new MunicipalityDto
        {
            Name = t.Item1,
            Code = t.Item2
        });
        return Ok(returnedList);
    }

}