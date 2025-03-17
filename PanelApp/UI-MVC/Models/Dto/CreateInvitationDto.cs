namespace PanelApp.UI.Web.Models.Dto;

public class CreateInvitationDto
{
    public int CandidateId { get; set; }
    public int PanelId { get; set; }
    public int LotteryId { get; set; }
    public PeriodDto Period { get; set; }
    public string Status { get; set; }
}