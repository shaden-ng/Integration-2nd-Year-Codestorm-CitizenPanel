#nullable enable
using PanelApp.BL.Domain.Suggestion;
using PanelApp.DAL.ExplorationRepository;
using PanelApp.BL.QuizManager; 
using Microsoft.Extensions.Logging; 

namespace PanelApp.BL.ExplorationManager
{
    public class ExplorationManager : IExplorationManager
    {
        private readonly IExplorationRepository _explorationRepository;
        private readonly IQuizManager _quizManager; 
        private ILogger<ExplorationManager> _logger; 
        
        public ExplorationManager(IExplorationRepository explorationRepository, IQuizManager quizManager, ILogger<ExplorationManager> logger)
        {
            _explorationRepository = explorationRepository;
            _quizManager = quizManager; 
            _logger = logger; 
        }

        public IEnumerable<PolicyResource> GetAllPolicyResources()
        {
            return _explorationRepository.GetAllPolicyResources();
        }

        public PolicyResource? GetPolicyResourceById(long id)
        {
            return _explorationRepository.GetPolicyResourceById(id);
        }

        public PolicyResource CreatePolicyResource(PolicyResource policyResource)
        {
            return _explorationRepository.AddPolicyResource(policyResource);
        }

        public void UpdatePolicyResource(PolicyResource policyResource)
        {
            _explorationRepository.UpdatePolicyResource(policyResource);
        }

        public void DeletePolicyResource(long id)
        {
            _explorationRepository.DeletePolicyResource(id);
        }

        public IEnumerable<PolicyResourceRule> GetAllPolicyResourceRules()
        {
            return _explorationRepository.GetAllPolicyResourceRules();
        }

        public PolicyResourceRule? GetPolicyResourceRuleById(long id)
        {
            return _explorationRepository.GetPolicyResourceRuleById(id);
        }

        public IEnumerable<PolicyResourceRule> GetRulesForPolicyResource(long policyResourceId)
        {
            return _explorationRepository.GetPolicyResourceRulesByResourceId(policyResourceId);
        }

        public PolicyResourceRule CreatePolicyResourceRule(PolicyResourceRule rule)
        {
            return _explorationRepository.AddPolicyResourceRule(rule);
        }

        public void UpdatePolicyResourceRule(PolicyResourceRule rule)
        {
            _explorationRepository.UpdatePolicyResourceRule(rule);
        }

        public void DeletePolicyResourceRule(long id)
        {
            _explorationRepository.DeletePolicyResourceRule(id);
        }

        public List<PolicySuggestion> EvaluateUserAnswers(long quizId, List<UserAnswersInput> userAnswers)
        {
            _logger.LogInformation($"Evaluating user answers for quiz ID: {quizId}");
            foreach (var answer in userAnswers)
            {
                _logger.LogInformation($"Question ID: {answer.QuestionId}, Answer Value: {answer.AnswerValue}");
            }
            var suggestions = new List<PolicySuggestion>();
            var quiz = _quizManager.GetQuiz(quizId); 

            if (quiz == null)
            {
                suggestions.Add(new PolicySuggestion { IsSuitable = false, Feedback = "Quiz niet gevonden of ongeldige quiz data." });
                return suggestions;
            }

            var allPolicyResources = GetAllPolicyResources();

            foreach (var resource in allPolicyResources)
            {
                var resourceRules = GetRulesForPolicyResource(resource.Id);
                
                bool resourceOverallSuitability = true; 
                var resourceFeedbackMessages = new List<string>();
                var resourceContributingRulesDescriptions = new List<string>();

                if (!resourceRules.Any())
                {
                    resourceOverallSuitability = false; 
                    resourceFeedbackMessages.Add($"Voor {resource.Name} zijn geen specifieke regels gedefinieerd. Het wordt als minder geschikt beschouwd.");
                }

                foreach (var rule in resourceRules)
                {
                    if (rule.Conditions != null && rule.Conditions.Any())
                    {
                        bool allConditionsMatch = true;
                        foreach (var condition in rule.Conditions)
                        {
                            var userAnswer = userAnswers.FirstOrDefault(ua => ua.QuestionId == condition.QuestionId);

                            if (userAnswer?.AnswerValue != condition.RequiredAnswerValue)
                            {
                                allConditionsMatch = false;
                                break;
                            }
                        }

                        if (allConditionsMatch)
                        {
                            if (rule.LeadsToUnsuitability)
                            {
                                resourceOverallSuitability = false;
                                resourceFeedbackMessages.Add($"De regel '{rule.RuleName}' maakt {resource.Name} minder geschikt.");
                            }
                            resourceContributingRulesDescriptions.Add(rule.RuleName ?? $"Een regel voor '{resource.Name}' is voldaan.");
                            if (!string.IsNullOrEmpty(rule.AdviceIfConditionMet))
                            {
                                resourceFeedbackMessages.Add(rule.AdviceIfConditionMet);
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(rule.AdviceIfConditionNotMet))
                            {
                                resourceFeedbackMessages.Add(rule.AdviceIfConditionNotMet);
                            }
                        }
                    }
                }
                
                suggestions.Add(new PolicySuggestion
                {
                    Resource = resource,
                    IsSuitable = resourceOverallSuitability,
                    Feedback = string.Join("\n", resourceFeedbackMessages),
                    ContributingRulesDescriptions = resourceContributingRulesDescriptions
                });
            }

            return suggestions;
        }
    }
}
