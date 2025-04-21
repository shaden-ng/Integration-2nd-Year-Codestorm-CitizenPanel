//using Microsoft.EntityFrameworkCore.Metadata.Internal;
//using PanelApp.BL.Domain.util;

using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.selection;

public class Criteria
{
    /*public T Type { get; set; }
    public CitizenCriteria CitizenCriteria { get; set; }
    public bool AskPanellist { get; set; } = false;
    public int Target { get; set; }
    public int Amount { get; set; }
    public ICollection<AnswerOption> AnswerOptions { get; set; }*/

    
    public long Id { get; set; }
    public string CriteriaKey { get; set; } //What are we looking at? eg: Gender, Transport
    public string CriteriaValue { get; set; } //What's the value we're looking at? eg: Male, Car
    public ICollection<Candidate> Candidates { get; set; }
}