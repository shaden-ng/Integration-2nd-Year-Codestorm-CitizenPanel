using PanelApp.BL.Domain.suggestion;

namespace PanelApp.DAL.quizRepository;

public interface IQuizRepository
{
    public Quiz ReadQuiz(long id);
    public Suggestion ReadSuggestion(long id);
    public Quiz ReadQuizWithQuestionsAndAnswers(long id);
    public Question ReadQuestion(long id);
}