#nullable enable
using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.BL.ExplorationManager 
{
    public interface IExplorationManager
    {
        IEnumerable<PolicyResource> GetAllPolicyResources();
        PolicyResource? GetPolicyResourceById(long id);
        PolicyResource CreatePolicyResource(PolicyResource policyResource);
        void UpdatePolicyResource(PolicyResource policyResource);
        void DeletePolicyResource(long id);

        IEnumerable<PolicyResourceRule> GetAllPolicyResourceRules();
        PolicyResourceRule? GetPolicyResourceRuleById(long id);
        IEnumerable<PolicyResourceRule> GetRulesForPolicyResource(long policyResourceId);
        PolicyResourceRule CreatePolicyResourceRule(PolicyResourceRule rule);
        void UpdatePolicyResourceRule(PolicyResourceRule rule);
        void DeletePolicyResourceRule(long id);
    
        List<PolicySuggestion> EvaluateUserAnswers(long quizId, List<UserAnswersInput> userAnswers);
    }
}

