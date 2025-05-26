using PanelApp.BL.Domain.util;

namespace PanelApp.UI.Web.Models.Dto;

public class InvitationDto
{
    // public int PanelName { get; set; } //TODO
    // public int CandidateName { get; set; }
    // public Panel Panel { get; set; }
    // public Candidate Candidate { get; set; }
    public string Status { get; set; }
    public long Id { get; set; }
    public string SecurityCode { get; set; } = Guid.NewGuid().ToString("N").Substring(0,8).ToUpper();
    public string Url { get; set; }
    public string QrCodeBase64  { get; set; }
    public Period Period { get; set; }
}