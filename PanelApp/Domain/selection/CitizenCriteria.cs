namespace PanelApp.BL.Domain.selection;

public class CitizenCriteria
{
    public long Id { get; set; }
    public bool Crossed { get; set; }
    public ICollection<CriteriaBase> Criterias { get; set; } = new List<CriteriaBase>();
}