using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.Domain.Util;

namespace PanelApp.DAL.QuizRepository;

public interface IQuizRepository
{
    IEnumerable<Question> ReadAllQuestions();
    Question ReadQuestionById(long id);
    Question CreateQuestion(Question question);
    void UpdateQuestion(Question question);
    void DeleteQuestion(long id);
    IEnumerable<AnswerOption> ReadAllAnswerOptions();
    AnswerOption ReadAnswerOptionById(long id);
    IEnumerable<AnswerOption> ReadAnswerOptionsByIds(IEnumerable<long> ids);
    AnswerOption CreateAnswerOption(AnswerOption option);
    void UpdateAnswerOption(AnswerOption option);
    void DeleteAnswerOption(long id);
    Quiz ReadQuiz(long quizId); 
    IEnumerable<Quiz> ReadAllQuizzes();
    IEnumerable<Question> ReadQuestionsByQuizId(long quizId);
}