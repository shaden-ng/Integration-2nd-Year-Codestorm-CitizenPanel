using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Selection;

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
    Admin GetCurrentAdmin();
    AdminPlatform GetAdminPlatform(long adminPlatformId);
    public PanelMember GetPanelMemberByEmail(string email);
    public PanelMember AddPanelMember(Candidate candidate, Panel panel);
}