using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.User;

namespace PanelApp.DAL.UserRepository;

public interface IUserRepository
{
    public Candidate ReadCandidate(long id);
    public Candidate ReadCandidateWithCharacteristics(long id);
    public Candidate CreateCandidate(Candidate candidate);
    public IEnumerable<Candidate> ReadAllCandidates();
    public IEnumerable<Candidate> ReadAllCandidatesWithNameAndCharacteristics();
    public void UpdateCandidate(Candidate candidate);
    public PanelMember ReadPanelMember(long id);
    public IEnumerable<Candidate> ReadCandidatesByCharacteristics(Dictionary<string,string> characteristics);
    Admin ReadCurrentAdmin(string userId);
    AdminPlatform ReadAdminPlatform(long adminPlatformId);
    public PanelMember ReadPanelMemberByEmail(string email);
    
    

    public void CreatePanelMember(PanelMember panelMember);
}