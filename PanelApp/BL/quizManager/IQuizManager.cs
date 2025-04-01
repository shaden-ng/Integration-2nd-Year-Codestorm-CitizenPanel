using PanelApp.BL.Domain.suggestion;

namespace PanelApp.BL.quizManager;

public interface IQuizManager
{
    public Quiz GetQuiz(long id);
    public Quiz GetQuizWithQuestionsAndAnswers(long id);
    public Suggestion GetSuggestion(long id);
    public Question GetQuestion(long id);
}