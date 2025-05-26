using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;

namespace PanelApp.DAL.SelectionRepository;

public interface IInvitationRepository
{
    public void CreateInvitation(Invitation invitation);
    public Invitation ReadInvitationWithPeriod(long id);
    public IEnumerable<Invitation> ReadAllInvitations();
    public void UpdateInvitation(Invitation invitation);
    public void DeleteInvitation(long id);
    public Invitation ReadInvitationWithCandidateAndPanelBySecurityCode(string securityCode);
    public Invitation ReadInvitationByCandidate(Candidate candidate);
    public Candidate ReadCandidate(long candidateId);
}