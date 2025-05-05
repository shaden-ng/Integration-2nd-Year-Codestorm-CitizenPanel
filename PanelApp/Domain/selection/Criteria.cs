using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Criteria
{
    public long Id { get; set; }
    public CitizenCharacteristic CitizenCharacteristic { get; set; }
    public bool AskPanellist { get; set; } = false;
    public int Target { get; set; }
    public int Amount { get; set; }
    public ICollection<AnswerOption> AnswerOptions { get; set; }
}