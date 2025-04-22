using PanelApp.BL.Domain.selection;

namespace PanelApp.BL.lotteryManager;

public interface ILotteryManager
{
    public IEnumerable<Lottery> GetAllLotteries();
}