using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Selection;

public class PanelCriteria
{
    public long Id { get; set; }
    public bool Crossed { get; set; }
    // public int Target { get; set; }
    // public int CurrentAmount { get; set; }
    [Required]
    public ICollection<Criteria> Criterias { get; set; } = new List<Criteria>();
}