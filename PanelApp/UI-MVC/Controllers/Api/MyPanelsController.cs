using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PanelApp.BL;
using PanelApp.UI.Web.Models.Dto;
using PanelApp.UI.Web.Models.Dto.CitizenPanel;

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

    [HttpGet("GetSubmunicipalityDetails")]
    public async Task<IActionResult> GetSubmunicipalityDetails([FromQuery]List<string>municipalityCodes)
    {
        if (municipalityCodes.IsNullOrEmpty())
        {
            return BadRequest("Missing code");
        }

        var data = await _geoDataService.GetSubmunicipalityDetails(municipalityCodes);
        var subDetails = new List<SubmunicipalityDto>();
        foreach (var sub in data.Item2)
        {
            subDetails.Add(new SubmunicipalityDto
            {
                Name=sub.name,
                Male=sub.male,
                Young = sub.young
            });
        }
        return Ok(new //Returns the total and a list of details to be processed by javascript
        {
            total = data.total,
            subs = subDetails
        });
    }

}