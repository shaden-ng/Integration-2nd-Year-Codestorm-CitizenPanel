using PanelApp.BL.Domain.citizenpanel;

namespace PanelApp.BL.Domain.selection;

public class SelectionLottery
{
    public ICollection<String> Criteria { get; set; }
    public Panel Panel { get; set; }
}