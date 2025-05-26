using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.Domain.Util;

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

    // Method to read a Quiz by its ID
    Quiz ReadQuiz(long quizId); 
    
    // Method to read all Quizzes
    IEnumerable<Quiz> ReadAllQuizzes();
    IEnumerable<Question> ReadQuestionsByQuizId(long quizId);
}