using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.suggestionManager;
using PanelApp.DAL.suggestionRepository;


namespace PanelApp.BL.suggestionManager;

public class PolicyManager : IPolicyManager
{
    private readonly IPolicyRepository _policyRepository;

    public PolicyManager(IPolicyRepository policyRepository)
    {
        _policyRepository = policyRepository;
    }

    // Existing suggestion methods...
    
    // Policy-related methods
    public Suggestion GetSuggestionById(long id)
    {
        return _policyRepository.GetSuggestionById(id);
    }

    public IEnumerable<Suggestion> GetAllSuggestions()
    {
        return _policyRepository.GetAllSuggestions();
    }

    public IEnumerable<Policy> GetAllPolicies()
    {
        return _policyRepository.GetAllPolicies();
    }

    public Policy GetPolicyById(long id)
    {
        return _policyRepository.GetPolicyById(id);
    }

    public void AddPolicy(Policy policy)
    {
        _policyRepository.AddPolicy(policy);
    }

    public void UpdatePolicy(Policy policy)
    {
        _policyRepository.UpdatePolicy(policy);
    }

    public void DeletePolicy(long id)
    {
        _policyRepository.DeletePolicy(id);
    }

    public IEnumerable<Policy> GetPoliciesBySuggestionId(long suggestionId)
    {
        return _policyRepository.GetPoliciesBySuggestionId(suggestionId);
    }
}
