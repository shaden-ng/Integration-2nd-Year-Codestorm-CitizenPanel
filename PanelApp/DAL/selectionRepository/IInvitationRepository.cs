using PanelApp.BL.Domain.selection;

namespace PanelApp.DAL.selectionRepository;

public interface IInvitationRepository
{
    void CreateInvitation(Invitation invitation);
    Invitation ReadInvitationById(int id);
    IEnumerable<Invitation> ReadAllInvitations();
    void UpdateInvitation(Invitation invitation);
    void DeleteInvitation(int id);
    Invitation ReadInvitationBySecurityCode(string securityCode);
}