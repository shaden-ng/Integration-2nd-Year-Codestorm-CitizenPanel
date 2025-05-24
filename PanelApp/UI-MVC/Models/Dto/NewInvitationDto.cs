using PanelApp.BL.Domain.Util;

namespace PanelApp.UI.Web.Models.Dto;

public class NewInvitationDto
{
    public int CandidateId { get; set; }
    public int PanelId { get; set; }
    public Period Period { get; set; }
    public string Status { get; set; }
}