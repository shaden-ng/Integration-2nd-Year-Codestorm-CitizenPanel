using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Selection;

public class PanelCriteria
{
    public long Id { get; set; }
    public ICollection<Criteria> Criterias { get; set; } = new List<Criteria>();
}