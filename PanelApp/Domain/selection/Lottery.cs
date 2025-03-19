using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Lottery
{
    public long Id { get; set; }
    public LotteryCategory LotteryCategory { get; set; }
    public ICollection<byte> CodeQr { get; set; }
    public ICollection<Invitation> Invitations { get; set; }
    public ICollection<SelectionLottery> SelectionLotteries { get; set; }
}