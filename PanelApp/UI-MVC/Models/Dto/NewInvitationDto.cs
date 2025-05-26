using PanelApp.BL.Domain.util;

namespace PanelApp.UI.Web.Models.Dto;

public class NewInvitationDto
{
    public long CandidateAmount { get; set; }
    // public long PanelId { get; set; }
    public Period Period { get; set; }
    public string KnownCharacteristic { get; set; }
}