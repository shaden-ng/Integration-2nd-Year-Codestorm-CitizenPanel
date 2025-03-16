using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Invitation
{
    public long Id { get; set; }
    public string InvitationCode { get; set; }
    public Period Period { get; set; }
    public ICollection<byte> CodeQr { get; set; }
    public Panel Panel { get; set; }
    public Candidate Candidate { get; set; }
    public Lottery Lottery { get; set; }
    public long CandidateId { get; set; }
    public long PanelId { get; set; }
    public bool Used { get; set; }
}