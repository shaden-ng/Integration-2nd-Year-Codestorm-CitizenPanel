using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Meeting;

public class Report
{
    public long Id { get; set; }
    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string Text { get; set; }
    public Recommendation Result { get; set; }
    public string File { get; set; }
    // public PanelPage PanelPage { get; set; }
    public Meeting Meeting { get; set; }
    // public long MeetingId { get; set; }
}