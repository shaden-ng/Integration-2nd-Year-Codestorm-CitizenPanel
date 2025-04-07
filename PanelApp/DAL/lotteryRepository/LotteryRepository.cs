using PanelApp.BL.Domain.selection;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.lotteryRepository;

public class LotteryRepository : ILotteryRepository
{
    private readonly PanelAppDbContext _context;
    
    public LotteryRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    
    public IEnumerable<Lottery> ReadAllLotteries()
    {
        return _context.Lotteries.ToList();
    }
}