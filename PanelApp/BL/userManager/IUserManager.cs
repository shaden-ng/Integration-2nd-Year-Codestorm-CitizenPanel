using PanelApp.BL.Domain.user;

namespace PanelApp.BL.userManager;


public interface IUserManager
{
    public Candidate GetCandidateById(long id);
    public Candidate AddCandidate(long id);
    public IEnumerable<Candidate> GetAllCandidates();
    public IEnumerable<Candidate> GetAllCandidatesWithName();
    public void UpdateCandidate(Candidate candidate, string securityCode);
    public PanelMember GetPanelMemberById(long id);
}