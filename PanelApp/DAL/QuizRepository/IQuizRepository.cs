using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;

namespace PanelApp.DAL.QuizRepository;

public interface IQuizRepository
{
    // Basic CRUD for Questions
    IEnumerable<Question> ReadAllQuestions();
    Question ReadQuestionById(long id);
    Question CreateQuestion(Question question);
    void UpdateQuestion(Question question);
    void DeleteQuestion(long id);
    
    // Basic CRUD for AnswerOptions
    IEnumerable<AnswerOption> ReadAllAnswerOptions();
    AnswerOption ReadAnswerOptionById(long id);
    IEnumerable<AnswerOption> ReadAnswerOptionsByIds(IEnumerable<long> ids);
    AnswerOption CreateAnswerOption(AnswerOption option);
    void UpdateAnswerOption(AnswerOption option);
    void DeleteAnswerOption(long id);
    
    // Basic read for Suggestions
    IEnumerable<Suggestion> ReadAllSuggestions();
    Suggestion ReadSuggestionById(long id);
}