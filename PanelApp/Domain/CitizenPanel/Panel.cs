using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.User.Role;

namespace PanelApp.BL.Domain.CitizenPanel;

public class Panel
{
    public long Id { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; }

    [StringLength(500)]
    public string Description { get; set; }
    [Required]
    public int Size { get; set; }
    public string Logo { get; set; }

    [Required]
    public Organization PanelManager { get; set; }

    public PanelCriteria PanelCriteria { get; set; }

    //invitation
    public long InvitationAmount { get; set; }
    public int MembersAmount { get; set; } = 0;
    public ICollection<Candidate> ReserveesList { get; set; } = new List<Candidate>();
    public ICollection<PanelMember> Members { get; set; }
    public ICollection<Invitation> Invitations { get; set; }

    // public ICollection<SelectionLottery> SelectionLotteries { get; set; }
    public ICollection<Survey> Surveys { get; set; }
    public PanelPage PanelPage { get; set; }
    public ICollection<Meeting.Meeting> Meetings { get; set; }
    public long InvitationId { get; set; }
}