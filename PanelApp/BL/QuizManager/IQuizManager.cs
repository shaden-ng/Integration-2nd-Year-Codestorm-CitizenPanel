using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.QuizManager;

public interface IQuizManager
{
    IEnumerable<Question> GetAllQuestions();
    IEnumerable<AnswerOption> GetAnswerOptions(IEnumerable<long> answerIds);
    Suggestion GetSuggestionByMinAverageWeight(double avgWeight);
}