using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.UserManager;


public interface IUserManager
{
    public Candidate GetCandidate(long id);
    public Candidate GetCandidateWithCharacteristics(long id);
    public Candidate AddCandidate(long id);
    public IEnumerable<Candidate> GetAllCandidates();
    public IEnumerable<Candidate> GetAllCandidatesWithNameAndCharacteristics();
    public void UpdateCandidate(Candidate candidate, string securityCode);
    public IEnumerable<Candidate> GetCandidatesByCharacteristics(Dictionary<string, string> characteristics);
    public PanelMember GetPanelMember(long id);
    PanelMember GetPanelMemberByUserName(string userName);
}