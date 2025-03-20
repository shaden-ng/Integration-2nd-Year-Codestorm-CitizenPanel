using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.userRepository;

public class UserRepository : IUserRepository
{
    private readonly PanelAppDbContext _context;

    public UserRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    
    public PanelMember ReadPanelMemberWithCandidateNameById(long id)
    {
        return _context.PanelMembers.Include(p => p.Name).FirstOrDefault(p => p.Id == id);
    }
    
    public Candidate AddCandidate(Candidate candidate)
    {
        _context.Candidates.Add(candidate);
        _context.SaveChanges();
        return candidate;
    }

    public IEnumerable<Candidate> ReadAllCandidates()
    {
        return _context.Candidates.ToList();
    }
}