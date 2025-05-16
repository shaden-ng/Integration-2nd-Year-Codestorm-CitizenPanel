using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.UserRepository;

public interface IUserRepository
{
    public Candidate ReadCandidate(long id);
    public Candidate CreateCandidate(Candidate candidate);
    public IEnumerable<Candidate> ReadAllCandidates();
    public IEnumerable<Candidate> ReadAllCandidatesWithName();
    public void UpdateCandidate(Candidate candidate, string securityCode);
    public PanelMember ReadPanelMember(long id);
    public IEnumerable<Candidate> ReadCandidatesByCharacteristics(Dictionary<string,string> characteristics);
    User ReadUserByUserName(string userName);
    PanelMember ReadPanelMemberByUserId(long userId);
    Admin ReadCurrentAdmin(string userId);

}