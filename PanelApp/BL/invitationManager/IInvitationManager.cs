using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.InvitationManager;

public interface IInvitationManager
{
    public Invitation AddInvitation(long candidateId, long panelId, DateTime periodStartDate, DateTime periodEndDate, string status);
    public bool VerifyCode(string securityCode);
    public Invitation GetInvitation(long id);
    public IEnumerable<Invitation> GetAllInvitations();
    public void ChangeInvitation(Invitation invitation);
    public void RemoveInvitation(long id);
    public byte[] GenerateQrCode(string url);
    public Invitation GetInvitationWithCandidateBySecurityCode(string securityCode);
    public Invitation GetInvitationByCandidate(Candidate candidate);
    public bool CloseInvitation(Invitation invitation);
}