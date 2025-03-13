using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.citizenpanel;

namespace PanelApp.BL.Domain.selection;

public class SelectionLottery
{
    public int Id { get; set; }
    public ICollection<String> Criteria { get; set; }
    public Panel Panel { get; set; }
    public Selection Selection { get; set; }
    public ICollection<Lottery> Lotteries { get; set; }
    public ICollection<SpreadData> SpreadDatas { get; set; }
}