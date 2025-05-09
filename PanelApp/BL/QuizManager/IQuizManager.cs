using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.QuizManager;

public interface IQuizManager
{
    // Question management
    IEnumerable<Question> GetAllQuestions();
    Question GetQuestionById(long questionId);
    Question CreateQuestion(Question question);
    void UpdateQuestion(Question question);
    void DeleteQuestion(long questionId);
    
    // Answer option management
    IEnumerable<AnswerOption> GetAllAnswerOptions();
    AnswerOption GetAnswerOptionById(long optionId);
    AnswerOption CreateAnswerOption(long questionId, AnswerOption option);
    void UpdateAnswerOption(long questionId, AnswerOption option);
    void DeleteAnswerOption(long ptionId);
    
    // Quiz specific operations
    IEnumerable<AnswerOption> GetAnswerOptions(IEnumerable<long> answerIds);
    Suggestion GetSuggestionByMinAverageWeight(double avgWeight);
    IEnumerable<Suggestion> GetAllSuggestions();
    Suggestion GetSuggestionById(long id);
}