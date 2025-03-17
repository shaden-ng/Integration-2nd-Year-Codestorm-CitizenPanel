using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.citizenpanel;

public class Panel
{
    public long Id { get; set; }
    public string Name { get; set; }
    public int Size { get; set; }
    public int Logo { get; set; }
    public long InvitationAmount { get; set; }
    public ICollection<PanelMember> ReserveesList { get; set; }
    public LotteryCategory LotteryCategory { get; set; }
    public ICollection<Question> Questions { get; set; }
    public ICollection<Invitation> Invitations { get; set; }
    public ICollection<SelectionLottery> SelectionLotteries { get; set; }
    public ICollection<Survey> Surveys { get; set; }
    public ICollection<PanelPage> PanelPages { get; set; }
    public long InvitationId { get; set; }
}