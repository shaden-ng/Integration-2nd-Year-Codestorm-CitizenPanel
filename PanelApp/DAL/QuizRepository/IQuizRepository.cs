using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;

namespace PanelApp.DAL.QuizRepository;

public interface IQuizRepository
{
    IEnumerable<Question> ReadAllQuestions();
    IEnumerable<AnswerOption> ReadAllAnswerOptions(IEnumerable<long> answerIds);
    Suggestion ReadSuggestionByWeight(double avgWeight);
    
}