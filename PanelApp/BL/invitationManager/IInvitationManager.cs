using PanelApp.BL.Domain.selection;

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
}