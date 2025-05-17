using PanelApp.BL.Domain.suggestion;

namespace PanelApp.BL.Domain.selection;

public class CriteriaBase
{
    public long Id { get; set; } 
    public bool AskPanellist { get; set; } = false;
    public int Target { get; set; }
    public int Amount { get; set; }
    
    public long CitizenCriteriaId { get; set; }  // Foreign key
    public CitizenCharacteristic CitizenCharacteristic { get; set; }
    
    public ICollection<AnswerOption> AnswerOptions { get; set; } = new List<AnswerOption>();
}