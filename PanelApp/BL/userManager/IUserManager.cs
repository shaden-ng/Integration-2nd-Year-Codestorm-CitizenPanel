using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.userManager;


public interface IUserManager
{
    public PanelMember GetPanelMemberById(long id);
    public void AddPanelMemberAsCandidate(long panelMemberId);
    public IEnumerable<Candidate> GetAllCandidates();
}