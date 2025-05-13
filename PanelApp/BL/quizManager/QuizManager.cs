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

    public IEnumerable<Question> GetAllQuestions()
    {
        return _quizRepository.ReadAllQuestions();
    }

    public IEnumerable<AnswerOption> GetAnswerOptions(IEnumerable<long> answerIds)
    {
        return _quizRepository.ReadAllAnswerOptions(answerIds);
    }

    public Suggestion GetSuggestionByMinAverageWeight(double avgWight)
    {
        // Get the suggestion with the Min Average Weight
        
        return _quizRepository.ReadSuggestionByWeight(avgWight);
    }
}