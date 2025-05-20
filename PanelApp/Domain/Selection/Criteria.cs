using PanelApp.BL.Domain.suggestion;

namespace PanelApp.BL.Domain.selection;

public class Criteria
{
    // public T Type { get; set; }
    public long Id { get; set; }
    public bool AskCandidate { get; set; } = false;

    public CitizenCharacteristic CitizenCharacteristic { get; set; } = new CitizenCharacteristic();
    //public int Target { get; set; }
    // public int CurrentAmount { get; set; }
    public int Percentage { get; set; }
    public ICollection<AnswerOption> AnswerOptions { get; set; } = new List<AnswerOption>();
}