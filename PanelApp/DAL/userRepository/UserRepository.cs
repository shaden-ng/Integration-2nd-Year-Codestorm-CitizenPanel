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
    
    public Candidate ReadCandidateById(long id)
    {
        return _context.Candidates
            .Include(c => c.Name)
            .FirstOrDefault(c => c.Id == id);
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

    public IEnumerable<Candidate> ReadAllCandidatesWithName()
    {
        return _context.Candidates.Include(c => c.Name);
    }

    public IEnumerable<Candidate> ReadAllCandidatesWithCriteria(Dictionary<string,string> requiredCriteria)
    {
        var query = _context.Candidates.Include(c => c.Criteria).AsQueryable();

        foreach (var kvp in requiredCriteria)
        {
            string key = kvp.Key.ToUpper();
            string value = kvp.Value.ToUpper();

            query = query.Where(c =>
                c.Criteria.Any(c => c.CriteriaKey == key && c.CriteriaValue == value));
        }
        return query.ToList();
    }
}