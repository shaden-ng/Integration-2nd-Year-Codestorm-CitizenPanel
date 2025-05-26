using PanelApp.BL.Domain.Suggestion;
using PanelApp.DAL.QuizRepository;
using PanelApp.DAL.AmbitionLevelRepository;

namespace PanelApp.BL.QuizManager;

public class QuizManager : IQuizManager
{
    private readonly IQuizRepository _quizRepository;
    private readonly IAmbitionLevelRepository _ambitionLevelRepository; // Added

    public QuizManager(IQuizRepository quizRepository, IAmbitionLevelRepository ambitionLevelRepository) // Modified constructor
    {
        _quizRepository = quizRepository;
        _ambitionLevelRepository = ambitionLevelRepository; // Added
    }
    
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
        if (existingQuestion == null)
        {
            throw new KeyNotFoundException($"Question with ID {question.Id} not found.");
        }
        
        ValidateQuestion(question);
        
        _quizRepository.UpdateQuestion(question);
    }

    public void DeleteQuestion(long questionId)
    {
        // Verify question exists before deletion
        var question = GetQuestionById(questionId);
        if (question == null)
        {
            throw new KeyNotFoundException($"Question with ID {questionId} not found.");
        }
        _quizRepository.DeleteQuestion(questionId);
    }

    public Quiz GetQuiz(long quizId)
    {
        var quiz = _quizRepository.ReadQuiz(quizId); 
        if (quiz == null)
        {
            throw new KeyNotFoundException($"Quiz with ID {quizId} not found.");
        }
        return quiz;
    }
    
    public IEnumerable<Quiz> GetAllQuizzes()
    {
        return _quizRepository.ReadAllQuizzes();
    }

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
        if (question == null)
        {
            throw new KeyNotFoundException($"Question with ID {questionId} not found.");
        }
        
        ValidateAnswerOption(option);
        
        return _quizRepository.CreateAnswerOption(option);
    }

    public void UpdateAnswerOption(long questionId, AnswerOption option)
    {
        if (option == null) throw new ArgumentNullException(nameof(option));
        
        // Verify both question and answer option exist
        var question = GetQuestionById(questionId);
        if (question == null)
        {
            throw new KeyNotFoundException($"Question with ID {questionId} not found.");
        }
        var existingOption = GetAnswerOptionById(option.Id);
        if (existingOption == null)
        {
            throw new KeyNotFoundException($"Answer option with ID {option.Id} not found.");
        }
        
        ValidateAnswerOption(option);
        _quizRepository.UpdateAnswerOption(option);
    }

    public void DeleteAnswerOption(long optionId)
    {
        // Verify answer option exists before deletion
        var option = GetAnswerOptionById(optionId);
        
        if (option == null)
        {
            throw new KeyNotFoundException($"Answer option with ID {optionId} not found.");
        }
        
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

    public IEnumerable<Question> GetQuestionsByQuizId(long quizId)
    {
        return _quizRepository.ReadQuestionsByQuizId(quizId);
    }

    // New implementation for AmbitionLevel
    public AmbitionLevel GetSuggestedAmbitionLevel(int totalScore)
    {
        var ambitionLevel = _ambitionLevelRepository.ReadAmbitionLevelByScore(totalScore);
        if (ambitionLevel == null)
        {
            var allLevels = _ambitionLevelRepository.ReadAllAmbitionLevelsWithDetails().OrderBy(al => al.MinScore).ToList();
            if (!allLevels.Any())
            {
                throw new InvalidOperationException("No ambition levels are defined in the system.");
            }
            if (totalScore < allLevels.First().MinScore)
            {
                return allLevels.First();
            }
            if (totalScore > allLevels.Last().MaxScore)
            {
                return allLevels.Last();
            }
            throw new KeyNotFoundException($"No ambition level found for score {totalScore}. Please check ambition level score ranges.");
        }
        return ambitionLevel;
    }

    public IEnumerable<AmbitionLevel> GetAllAmbitionLevelsWithDetails()
    {
        return _ambitionLevelRepository.ReadAllAmbitionLevelsWithDetails();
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