using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.suggestion;

namespace PanelApp.UI.Web.Models;

public class NewCriteriaViewModel
{
    public bool AskCandidate { get; set; }
    public CitizenCharacteristic CitizenCharacteristic { get; set; }
    public List<AnswerOption> AnswerOptions { get; set; } = new List<AnswerOption>();
}