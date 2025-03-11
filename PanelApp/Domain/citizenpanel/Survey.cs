using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.citizenpanel;

public class Survey
{
    public ICollection<Question> Questions { get; set; }
    public PanelMember PanelMember { get; set; }
    public Organization Organization { get; set; }
    [Key]
    public Panel Panel { get; set; }
}