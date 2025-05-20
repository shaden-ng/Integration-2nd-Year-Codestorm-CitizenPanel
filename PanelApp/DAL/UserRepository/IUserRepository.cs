using PanelApp.BL.Domain.citizenPanel;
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
    Admin ReadCurrentAdmin(string userId);
    AdminPlatform ReadAdminPlatform(long adminPlatformId);

    public void CreatePanelMember(PanelMember panelMember);
}