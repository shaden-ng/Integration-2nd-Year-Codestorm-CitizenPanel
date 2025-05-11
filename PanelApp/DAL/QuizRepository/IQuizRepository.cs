using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;

namespace PanelApp.DAL.QuizRepository;

public interface IQuizRepository
{
    public IEnumerable<Question> ReadAllQuestions();
    public IEnumerable<AnswerOption> ReadAllAnswerOptions(IEnumerable<long> answerIds);
    public Suggestion ReadSuggestionByWeight(double avgWeight);
}