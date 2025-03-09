using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Invitation
{
    public String InvitationCode { get; set; }
    public Period Period { get; set; }
    public ICollection<byte> CodeQr { get; set; }
    public Panel Panel { get; set; }
}