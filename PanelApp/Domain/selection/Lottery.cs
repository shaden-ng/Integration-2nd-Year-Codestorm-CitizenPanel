using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Lottery
{
    public LotteryCategory LotteryCategory { get; set; }
    public ICollection<byte> CodeQr { get; set; }
}