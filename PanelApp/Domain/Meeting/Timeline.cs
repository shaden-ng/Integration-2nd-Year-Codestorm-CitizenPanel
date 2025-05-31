using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;

namespace PanelApp.BL.Domain.Meeting;

public class Timeline
{
    public long Id { get; set; }
    public long PanelPageId { get; set; }
    
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Title { get; set; }
    public ICollection<Step> Steps { get; set; }
    public PanelPage PanelPage { get; set; }
}