using PanelApp.BL.Domain.Util;

namespace PanelApp.UI.Web.Models.Dto.Selection;

public class InvitationDto
{
    public string Status { get; set; }
    public long Id { get; set; }
    public string SecurityCode { get; set; } = Guid.NewGuid().ToString("N").Substring(0,8).ToUpper();
    public string Url { get; set; }
    public string QrCodeBase64  { get; set; }
    public Period Period { get; set; }
}