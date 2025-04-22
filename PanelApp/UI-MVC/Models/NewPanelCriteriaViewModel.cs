using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.util;

namespace PanelApp.UI.Web.Models;

public class NewPanelCriteriaViewModel
{
    public bool Crossed { get; set; }
    public int Target { get; set; }
    public ICollection<Criteria> Criterias { get; set; } = new List<Criteria>();
}