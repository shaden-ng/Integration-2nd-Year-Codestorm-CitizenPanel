using PanelApp.BL.Domain.suggestion;
using PanelApp.DAL.quizRepository;
using PanelApp.DAL.userRepository;

namespace PanelApp.BL.quizManager;

public class QuizManager : IQuizManager
{
    private readonly IQuizRepository _quizRepository;

    public QuizManager(IQuizRepository quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public Quiz GetQuiz(long id)
    {
        return _quizRepository.ReadQuiz(id);
    }
    public Quiz GetQuizWithQuestionsAndAnswers(long id)
    {
        return _quizRepository.ReadQuizWithQuestionsAndAnswers(id);
    }

    public Suggestion GetSuggestion(long id)
    {
        return _quizRepository.ReadSuggestion(id);
    }

    public Question GetQuestion(long id)
    {
        return _quizRepository.ReadQuestion(id);
    }

    
}