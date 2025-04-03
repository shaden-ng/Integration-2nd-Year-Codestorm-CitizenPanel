using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.selectionRepository;

public interface IInvitationRepository
{
    void CreateInvitation(Invitation invitation);
    Invitation ReadInvitationById(long id);
    IEnumerable<Invitation> ReadAllInvitations();
    void UpdateInvitation(Invitation invitation);
    void DeleteInvitation(long id);
    Invitation ReadInvitationWithCandidateBySecurityCode(string securityCode);
    Invitation ReadInvitationByCandidate(Candidate candidate);
}