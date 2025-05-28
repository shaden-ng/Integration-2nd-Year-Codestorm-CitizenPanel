using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Selection;

public class Lottery
{
    public long Id { get; set; }
    // public LotteryCategory LotteryCategory { get; set; }
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; }
    // public ICollection<Invitation> Invitations { get; set; }
    // public ICollection<SelectionLottery> SelectionLotteries { get; set; }
}