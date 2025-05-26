using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.user;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.UserRepository;

public class UserRepository : IUserRepository
{
    private readonly PanelAppDbContext _context;

    public UserRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    
    public Candidate ReadCandidate(long id)
    {
        return _context.Candidates
            .Include(c => c.Name)
            .Single(c => c.Id == id);
    }

    public Candidate ReadCandidateWithCharacteristics(long id)
    {
        return _context.Candidates
            .Include(c => c.Name)
            .Include(c => c.Characteristics)
            .Single(c => c.Id == id);
    }

    public Candidate CreateCandidate(Candidate candidate)
    {
        _context.Candidates.Add(candidate);
        _context.SaveChanges();
        return candidate;
    }

    public IEnumerable<Candidate> ReadAllCandidates()
    {
        return _context.Candidates.ToList();
    }

    public IEnumerable<Candidate> ReadAllCandidatesWithNameAndCharacteristics()
    {
        return _context.Candidates.Include(c => c.Name).Include(c=> c.Characteristics);
    }

    public void UpdateCandidate(Candidate candidate)
    {
        _context.Candidates.Update(candidate);
        _context.SaveChanges();
    }

    public PanelMember ReadPanelMember(long id)
    {
        return _context.PanelMembers.Find(id);
    }

    public IEnumerable<Candidate> ReadCandidatesByCharacteristics(Dictionary<string,string> characteristics)
    {
        var query = _context.Candidates.Include(c => c.Characteristics).AsQueryable();

        foreach (var kvp in characteristics)
        {
            string key = kvp.Key.ToUpper();
            string value = kvp.Value.ToUpper();

            query = query.Where(c =>
                c.Characteristics.Any(c => c.CharacteristicKey == key && c.CharacteristicValue == value));
        }

        return query.ToList();
    }
    
    public User ReadUserByUserName(string userName)
    {
        return _context.Users.SingleOrDefault(u => u.Name == userName);
    }

    public PanelMember ReadPanelMemberByUserId(long userId)
    {
        return _context.PanelMembers.SingleOrDefault(pm => pm.Id == userId);
    }
}