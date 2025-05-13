using PanelApp.BL.Domain.suggestion;

namespace PanelApp.BL.suggestionManager;

public interface IPolicyManager
{
    // Existing suggestion methods...
    
    // Existing suggestion methods...
    Suggestion GetSuggestionById(long id);
    IEnumerable<Suggestion> GetAllSuggestions();
    
    // Policy-related methods
    IEnumerable<Policy> GetAllPolicies();
    Policy GetPolicyById(long id);
    void AddPolicy(Policy policy);
    void UpdatePolicy(Policy policy);
    void DeletePolicy(long id);
    IEnumerable<Policy> GetPoliciesBySuggestionId(long suggestionId);
}
