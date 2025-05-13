using Microsoft.AspNetCore.Mvc;
using PanelApp.BL.LotteryManager;

namespace PanelApp.UI.Web.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class LotteriesController : ControllerBase
{
    private readonly ILotteryManager _lotteryManager;

    public LotteriesController(ILotteryManager lotteryManager)
    {
        _lotteryManager = lotteryManager;
    }

    [HttpGet]
    public IActionResult GetLotteries()
    {
        var lotteries = _lotteryManager.GetAllLotteries()
            .Select(lottery => new { lottery.Id, lottery.Name });
        return Ok(lotteries);
    }
    
}