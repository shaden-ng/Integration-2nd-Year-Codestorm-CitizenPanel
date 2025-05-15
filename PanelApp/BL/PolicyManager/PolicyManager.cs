using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.PolicyManager;
using PanelApp.DAL.PolicyRepository;

public class PolicyManager : IPolicyManager
{
    private readonly IPolicyRepository _policyRepository;

    public PolicyManager(IPolicyRepository policyRepository)
    {
        _policyRepository = policyRepository;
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
