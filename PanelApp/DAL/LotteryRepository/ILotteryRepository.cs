using PanelApp.BL.Domain.Selection;

namespace PanelApp.DAL.LotteryRepository;

public interface ILotteryRepository
{
    IEnumerable<Lottery> ReadAllLotteries();
}