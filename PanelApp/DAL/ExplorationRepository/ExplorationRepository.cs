#nullable enable
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.ExplorationRepository
{
    public class ExplorationRepository : IExplorationRepository
    {
        private readonly PanelAppDbContext _context;

        public ExplorationRepository(PanelAppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<PolicyResource> GetAllPolicyResources()
        {
            return _context.PolicyResources.ToList();
        }

        public PolicyResource? GetPolicyResourceById(long id)
        {
            return _context.PolicyResources.Find(id);
        }

        public PolicyResource AddPolicyResource(PolicyResource policyResource)
        {
            _context.PolicyResources.Add(policyResource);
            _context.SaveChanges();
            return policyResource;
        }

        public void UpdatePolicyResource(PolicyResource policyResource)
        {
            _context.Entry(policyResource).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeletePolicyResource(long id)
        {
            var policyResource = _context.PolicyResources.Find(id);
            if (policyResource != null)
            {
                _context.PolicyResources.Remove(policyResource);
                _context.SaveChanges();
            }
        }

        public IEnumerable<PolicyResourceRule> GetAllPolicyResourceRules()
        {
            return _context.PolicyResourceRules
                .Include(r => r.Conditions)
                .Include(r => r.PolicyResource)
                .ToList();
        }

        public PolicyResourceRule? GetPolicyResourceRuleById(long id)
        {
            return _context.PolicyResourceRules
                .Include(r => r.Conditions)
                .Include(r => r.PolicyResource)
                .SingleOrDefault(r => r.Id == id);
        }

        public IEnumerable<PolicyResourceRule> GetPolicyResourceRulesByResourceId(long policyResourceId)
        {
            return _context.PolicyResourceRules
                .Where(r => r.PolicyResourceId == policyResourceId)
                .Include(r => r.Conditions)
                .Include(r => r.PolicyResource)
                .ToList();
        }

        public PolicyResourceRule AddPolicyResourceRule(PolicyResourceRule rule)
        {
            _context.PolicyResourceRules.Add(rule);
            _context.SaveChanges();
            return rule;
        }

        public void UpdatePolicyResourceRule(PolicyResourceRule rule)
        {
            _context.Entry(rule).State = EntityState.Modified;
            foreach (var condition in rule.Conditions)
            {
                _context.Entry(condition).State = _context.RuleConditions.Any(rc => rc.Id == condition.Id) 
                                                    ? EntityState.Modified 
                                                    : EntityState.Added;
            }
            _context.SaveChanges();
        }

        public void DeletePolicyResourceRule(long id)
        {
            var rule = _context.PolicyResourceRules.Find(id);
            if (rule != null)
            {
                _context.PolicyResourceRules.Remove(rule);
                _context.SaveChanges();
            }
        }

        public IEnumerable<RuleCondition> GetConditionsForRule(long ruleId)
        {
            return _context.RuleConditions
                .Where(c => c.PolicyResourceRuleId == ruleId)
                .ToList();
        }

        public IEnumerable<PolicyResourceRule> GetAllRulesWithDetails()
        {
            return _context.PolicyResourceRules
                .Include(r => r.PolicyResource)
                .Include(r => r.Conditions)
                .ToList();
        }
    }
}
