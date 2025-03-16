using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.citizenpanel;

public class Survey
{
    public long Id { get; set; }
    public ICollection<Question> Questions { get; set; }
    public ICollection<PanelMember> PanelMembers { get; set; }
    public Organization Organization { get; set; }
    public Panel Panel { get; set; }
    public long PanelMemberId { get; set; }
}