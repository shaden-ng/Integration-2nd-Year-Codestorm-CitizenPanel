using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.User;

namespace PanelApp.BL.UserManager;


public interface IUserManager
{
    public Candidate GetCandidateById(long id);
    public Candidate AddCandidate(long id);
    public IEnumerable<Candidate> GetAllCandidates();
    public IEnumerable<Candidate> GetAllCandidatesWithName();
    public void UpdateCandidate(Candidate candidate, string securityCode);
    public IEnumerable<Candidate> GetCandidatesByCharacteristics(Dictionary<string, string> characteristics);
    Admin GetCurrentAdmin();
    AdminPlatform GetAdminPlatform(long adminPlatformId);
    public PanelMember GetPanelMemberByEmail(string email);
}