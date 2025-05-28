using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.User.Role;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.CitizenPanel;

public class Panel
{
    public long Id { get; set; }
    public string Name { get; set; }
    
    public string Description { get; set; }
    public int Size { get; set; }
    public string Logo { get; set; }
    
    [Required]
    public Organization PanelManager { get; set; }
    // public User PanelManager { get; set; }
    public PanelCriteria PanelCriteria { get; set; }
    
    //invitation
    public long InvitationAmount { get; set; }
    public int MembersAmount { get; set; } = 0;
    public ICollection<Candidate> ReserveesList { get; set; }
    public ICollection<PanelMember> Members { get; set; }
    public LotteryCategory LotteryCategory { get; set; }
    public ICollection<Invitation> Invitations { get; set; }
    // public ICollection<SelectionLottery> SelectionLotteries { get; set; }
    public ICollection<Survey> Surveys { get; set; }
    public PanelPage PanelPage { get; set; }
    public ICollection<Meeting.Meeting> Meetings { get; set; }
    public long InvitationId { get; set; }
    // public CitizenCharacteristic CitizenCharacteristic { get; set; }
    //public CitizenCharacteristic CitizenCharacteristic { get; set; }
    public bool IsPublic { get; set; }
}