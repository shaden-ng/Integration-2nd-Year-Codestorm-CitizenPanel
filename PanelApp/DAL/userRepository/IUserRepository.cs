using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.userRepository;

public interface IUserRepository
{
    public Candidate ReadCandidateById(long id);
    public Candidate CreateCandidate(Candidate candidate);
    public IEnumerable<Candidate> ReadAllCandidates();
    IEnumerable<Candidate> ReadAllCandidatesWithName();
    public void UpdateCandidate(Candidate candidate, string securityCode);
    PanelMember ReadPanelMemberById(long id);
    IEnumerable<Candidate> ReadCandidatesByCharacteristics(Dictionary<string,string> characteristics);
}