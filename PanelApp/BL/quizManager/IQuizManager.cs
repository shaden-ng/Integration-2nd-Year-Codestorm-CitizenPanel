using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.QuizManager;

public interface IQuizManager
{
    public IEnumerable<Question> GetAllQuestions();
    public IEnumerable<AnswerOption> GetAnswerOptions(IEnumerable<long> answerIds);
    public Suggestion GetSuggestionByMinAverageWeight(double avgWeight);
}