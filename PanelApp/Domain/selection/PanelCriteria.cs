namespace PanelApp.BL.Domain.selection;

public class PanelCriteria
{
    public long Id { get; set; }
    public bool Crossed { get; set; }
    // public int Target { get; set; }
    // public int CurrentAmount { get; set; }
    public ICollection<Criteria> Criterias { get; set; } = new List<Criteria>();
}