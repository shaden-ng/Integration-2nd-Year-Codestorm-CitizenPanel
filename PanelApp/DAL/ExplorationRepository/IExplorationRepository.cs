using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.DAL.ExplorationRepository
{
    public interface IExplorationRepository
    {
        IEnumerable<PolicyResource> GetAllPolicyResources();
        PolicyResource GetPolicyResourceById(long id);
        PolicyResource AddPolicyResource(PolicyResource policyResource);
        void UpdatePolicyResource(PolicyResource policyResource);
        void DeletePolicyResource(long id);

        IEnumerable<PolicyResourceRule> GetAllPolicyResourceRules();
        PolicyResourceRule GetPolicyResourceRuleById(long id);
        IEnumerable<PolicyResourceRule> GetPolicyResourceRulesByResourceId(long policyResourceId);
        PolicyResourceRule AddPolicyResourceRule(PolicyResourceRule rule);
        void UpdatePolicyResourceRule(PolicyResourceRule rule);
        void DeletePolicyResourceRule(long id);

        IEnumerable<RuleCondition> GetConditionsForRule(long ruleId);
        
        IEnumerable<PolicyResourceRule> GetAllRulesWithDetails();
    }
}
