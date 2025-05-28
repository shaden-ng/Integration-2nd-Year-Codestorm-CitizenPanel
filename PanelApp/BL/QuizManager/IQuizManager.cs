using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.BL.QuizManager;

public interface IQuizManager
{
    IEnumerable<Question> GetAllQuestions();
    Question GetQuestion(long questionId);
    Question CreateQuestion(Question question);
    void UpdateQuestion(Question question);
    void DeleteQuestion(long questionId);
    

    Quiz GetQuiz(long quizId); 
    IEnumerable<Quiz> GetAllQuizzes();
    IEnumerable<AnswerOption> GetAnswerOptions(IEnumerable<long> answerIds);
    IEnumerable<Question> GetQuestionsByQuizId(long quizId);
    
    AmbitionLevel GetSuggestedAmbitionLevel(int totalScore);
    IEnumerable<AmbitionLevel> GetAllAmbitionLevelsWithDetails();
}