using PanelApp.BL.Domain.selection;

namespace PanelApp.DAL.LotteryRepository;

public interface ILotteryRepository
{
    IEnumerable<Lottery> ReadAllLotteries();
}