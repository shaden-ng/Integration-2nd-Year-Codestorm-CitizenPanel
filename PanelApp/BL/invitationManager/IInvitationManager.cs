using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.InvitationManager;

public interface IInvitationManager
{
    Invitation AddInvitation(long panelMembersAmount, long panelId, DateTime periodStartDate, DateTime periodEndDate, string status/*, Dictionary<string, string> characteristics*/);
    bool VerifyCode(string securityCode);
    Invitation GetInvitation(long id);
    IEnumerable<Invitation> GetAllInvitations();
    void ChangeInvitation(Invitation invitation);
    void RemoveInvitation(long id);
    byte[] GenerateQrCode(string url);
    
    Invitation GetInvitationWithCandidateBySecurityCode(string securityCode);
    Invitation GetInvitationByCandidate(Candidate candidate);
    bool CloseInvitation(Invitation invitation);
}