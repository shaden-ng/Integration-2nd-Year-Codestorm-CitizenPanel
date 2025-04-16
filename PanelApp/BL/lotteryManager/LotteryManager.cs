using PanelApp.BL.Domain.selection;
using PanelApp.DAL.lotteryRepository;

namespace PanelApp.BL.lotteryManager;

public class LotteryManager : ILotteryManager
{
    private readonly ILotteryRepository _lotteryRepository;
    
    public LotteryManager(ILotteryRepository lotteryRepository)
    {
        _lotteryRepository = lotteryRepository;
    }
    
    public IEnumerable<Lottery> GetAllLotteries()
    {
        return _lotteryRepository.ReadAllLotteries();
    }
}