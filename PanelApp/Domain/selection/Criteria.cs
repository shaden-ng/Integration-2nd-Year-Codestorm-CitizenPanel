using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Criteria
{
    // public T Type { get; set; }
    public long Id { get; set; }
    public string CriteriaName { get; set; }
    public bool AskCandidate { get; set; } = false;
    public int Target { get; set; }
    public int CurrentAmount { get; set; }
    public ICollection<AnswerOption> AnswerOptions { get; set; }
}