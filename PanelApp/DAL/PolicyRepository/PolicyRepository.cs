using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.suggestion;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.PolicyRepository;

public class PolicyRepository : IPolicyRepository
{
    private readonly PanelAppDbContext _context;

    public PolicyRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    
    // Policy-related methods

    public IEnumerable<Policy> GetAllPolicies()
    {
        return _context.Policies
            .Include(p => p.Suggestion)
            .ToList();
    }

    public Policy GetPolicyById(long id)
    {
        return _context.Policies
            .Include(p => p.Suggestion)
            .FirstOrDefault(p => p.Id == id);
    }

    public void AddPolicy(Policy policy)
    {
        _context.Policies.Add(policy);
        _context.SaveChanges();
    }

    public void UpdatePolicy(Policy policy)
    {
        policy.ModifiedAt = DateTime.Now;
        _context.Policies.Update(policy);
        _context.SaveChanges();
    }

    public void DeletePolicy(long id)
    {
        var policy = _context.Policies.Find(id);
        if (policy != null)
        {
            _context.Policies.Remove(policy);
            _context.SaveChanges();
        }
    }

    public IEnumerable<Policy> GetPoliciesBySuggestionId(long suggestionId)
    {
        return _context.Policies
            .Where(p => p.SuggestionId == suggestionId)
            .ToList();
    }
}
