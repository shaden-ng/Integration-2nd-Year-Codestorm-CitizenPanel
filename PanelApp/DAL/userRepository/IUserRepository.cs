using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.userRepository;

public interface IUserRepository
{
    public PanelMember ReadPanelMemberWithCandidateNameById(long id);
    public Candidate AddCandidate(Candidate candidate);
    public IEnumerable<Candidate> ReadAllCandidates();
}