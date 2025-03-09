using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.selection;

namespace PanelApp.BL.Domain.user;

public class Organization
{
    public int Id { get; set; }
    public double Population { get; set; }
    public double SubmancipalityAmount { get; set; }
    public ICollection<Selection> Selections { get; set; }
    public ICollection<Panel> Panels { get; set; }
}