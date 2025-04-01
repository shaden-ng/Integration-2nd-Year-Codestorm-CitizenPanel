using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.InvitationManager;

public interface IInvitationManager
{
    void AddInvitation(Invitation invitation);
    bool VerifyCode(string invitationCode);
    Invitation GetInvitationById(int id);
    IEnumerable<Invitation> GetAllInvitations();
    void UpdateInvitation(Invitation invitation);
    void DeleteInvitation(int id);
    byte[] GenerateQrCode(string url);
    
    Invitation GetInvitationBySecurityCode(string securityCode);
    Invitation GetInvitationByCandidate(Candidate candidate);
    bool CloseInvitation(Invitation invitation);
    Invitation GetInvitationWithCandidate(long id);
}