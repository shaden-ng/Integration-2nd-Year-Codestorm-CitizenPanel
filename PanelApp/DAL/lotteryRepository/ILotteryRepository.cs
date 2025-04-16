using PanelApp.BL.Domain.selection;

namespace PanelApp.DAL.lotteryRepository;

public interface ILotteryRepository
{
    IEnumerable<Lottery> ReadAllLotteries();
}