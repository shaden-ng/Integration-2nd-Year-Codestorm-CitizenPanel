using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;
using PanelApp.DAL.QuizRepository;

namespace PanelApp.BL.QuizManager;

public class QuizManager : IQuizManager
{
    private readonly IQuizRepository _quizRepository;

    public QuizManager(IQuizRepository quizRepository)
    {
        _quizRepository = quizRepository;
    }

    // Question management with business logic
    public IEnumerable<Question> GetAllQuestions()
    {
        return _quizRepository.ReadAllQuestions();
    }

    public Question GetQuestionById(long questionId)
    {
        var question = _quizRepository.ReadQuestionById(questionId);
        if (question == null)
        {
            throw new KeyNotFoundException($"Question with ID {questionId} not found.");
        }
        return question;
    }

    public Question CreateQuestion(Question question)
    {
        ValidateQuestion(question);
        return _quizRepository.CreateQuestion(question);
    }

    public void UpdateQuestion(Question question)
    {
        if (question == null) throw new ArgumentNullException(nameof(question));
        
        // Verify question exists
        var existingQuestion = GetQuestionById(question.Id);
        ValidateQuestion(question);
        
        _quizRepository.UpdateQuestion(question);
    }

    public void DeleteQuestion(long questionId)
    {
        // Verify question exists before deletion
        var question = GetQuestionById(questionId);
        _quizRepository.DeleteQuestion(questionId);
    }

    // Answer option management with business logic
    public IEnumerable<AnswerOption> GetAllAnswerOptions()
    {
        return _quizRepository.ReadAllAnswerOptions();
    }

    public AnswerOption GetAnswerOptionById(long optionId)
    {
        var option = _quizRepository.ReadAnswerOptionById(optionId);
        if (option == null)
        {
            throw new KeyNotFoundException($"Answer option with ID {optionId} not found.");
        }
        return option;
    }

    public AnswerOption CreateAnswerOption(long questionId, AnswerOption option)
    {
        if (option == null) throw new ArgumentNullException(nameof(option));
        
        // Verify question exists
        var question = GetQuestionById(questionId);
        ValidateAnswerOption(option);
        
        return _quizRepository.CreateAnswerOption(option);
    }

    public void UpdateAnswerOption(long questionId, AnswerOption option)
    {
        if (option == null) throw new ArgumentNullException(nameof(option));
        
        // Verify both question and answer option exist
        var question = GetQuestionById(questionId);
        var existingOption = GetAnswerOptionById(option.Id);
        
        ValidateAnswerOption(option);
        _quizRepository.UpdateAnswerOption(option);
    }

    public void DeleteAnswerOption(long optionId)
    {
        // Verify answer option exists before deletion
        var option = GetAnswerOptionById(optionId);
        _quizRepository.DeleteAnswerOption(optionId);
    }

    // Quiz specific operations with business logic
    public IEnumerable<AnswerOption> GetAnswerOptions(IEnumerable<long> answerIds)
    {
        if (answerIds == null || !answerIds.Any())
        {
            throw new ArgumentException("Answer IDs cannot be null or empty.");
        }
        var options = _quizRepository.ReadAnswerOptionsByIds(answerIds);
        if (!options.Any())
        {
            throw new KeyNotFoundException("No answer options found for the provided IDs.");
        }
        return options;
    }

    public Suggestion GetSuggestionByMinAverageWeight(double avgWeight)
    {
        if (avgWeight < 0)
        {
            throw new ArgumentException("Average weight cannot be negative.");
        }
        
        var suggestions = _quizRepository.ReadAllSuggestions()
            .Where(s => s.MinAverageWeight <= avgWeight)
            .OrderByDescending(s => s.MinAverageWeight);
            
        return suggestions.FirstOrDefault();
    }

    public IEnumerable<Suggestion> GetAllSuggestions()
    {
        return _quizRepository.ReadAllSuggestions();
    }

    public Suggestion GetSuggestionById(long id)
    {
        var suggestion = _quizRepository.ReadSuggestionById(id);
        if (suggestion == null)
        {
            throw new KeyNotFoundException($"Suggestion with ID {id} not found.");
        }
        return suggestion;
    }

    // Private validation methods
    private void ValidateQuestion(Question question)
    {
        if (question == null) throw new ArgumentNullException(nameof(question));
        if (string.IsNullOrWhiteSpace(question.Description))
        {
            throw new ArgumentException("Question description cannot be empty.");
        }
        if (question.Options == null || !question.Options.Any())
        {
            throw new ArgumentException("Question must have at least one answer option.");
        }
        if (string.IsNullOrWhiteSpace(question.CorrectAnswer))
        {
            throw new ArgumentException("Question must have a correct answer specified.");
        }
    }

    private void ValidateAnswerOption(AnswerOption option)
    {
        if (option == null) throw new ArgumentNullException(nameof(option));
        if (string.IsNullOrWhiteSpace(option.Description))
        {
            throw new ArgumentException("Answer option description cannot be empty.");
        }
        if (option.Weight < 0 || option.Weight > 100)
        {
            throw new ArgumentException("Answer option weight must be between 0 and 100.");
        }
    }
}