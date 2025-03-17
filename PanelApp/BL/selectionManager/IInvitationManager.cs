using PanelApp.BL.Domain.selection;

namespace PanelApp.BL.selectionManager;

public interface IInvitationManager
{
    void AddInvitation(Invitation invitation);
    Invitation GetInvitationById(int id);
    IEnumerable<Invitation> GetAllInvitations();
    void UpdateInvitation(Invitation invitation);
    void DeleteInvitation(int id);
    byte[] GenerateQrCode(string url);
}