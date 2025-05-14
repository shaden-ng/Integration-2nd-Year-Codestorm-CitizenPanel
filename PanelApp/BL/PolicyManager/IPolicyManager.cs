using PanelApp.BL.Domain.suggestion;

namespace PanelApp.BL.PolicyManager;

public interface IPolicyManager
{
    // Policy-related methods
    IEnumerable<Policy> GetAllPolicies();
    Policy GetPolicyById(long id);
    void AddPolicy(Policy policy);
    void UpdatePolicy(Policy policy);
    void DeletePolicy(long id);
    IEnumerable<Policy> GetPoliciesBySuggestionId(long suggestionId);
}
