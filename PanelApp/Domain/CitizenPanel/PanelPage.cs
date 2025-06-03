using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.Util;
using File = PanelApp.BL.Domain.Meeting.File;

namespace PanelApp.BL.Domain.CitizenPanel;

public class PanelPage
{
    public long Id { get; set; }
    public ICollection<Content> Contents { get; set; }
    public ICollection<ProgressPost> ProgressPosts { get; set; }
    // public InformationType InformationType { get; set; }
    public Status Status { get; set; }
    public ICollection<Recommendation> Recommendations { get; set; }
    // public ICollection<Report> Report { get; set; }
    
    // Relationship with Post
    public ICollection<Post> Posts { get; set; }
    
    [Required]
    public Panel Panel { get; set; }
    public Timeline Timeline { get; set; }
    public ICollection<Meeting.Meeting> Meetings { get; set; }
    public ICollection<File> Files { get; set; } = new List<File>();
}