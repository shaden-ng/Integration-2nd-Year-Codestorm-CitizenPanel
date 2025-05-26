using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.BL.QuizManager;

public interface 
    IQuizManager
{
    // Question management
    IEnumerable<Question> GetAllQuestions();
    Question GetQuestionById(long questionId);
    Question CreateQuestion(Question question);
    void UpdateQuestion(Question question);
    void DeleteQuestion(long questionId);
    
    // Quiz specific operations
    Quiz GetQuiz(long quizId); // Added method to get a quiz by ID
    IEnumerable<Quiz> GetAllQuizzes(); // Method to get all quizzes
    IEnumerable<AnswerOption> GetAnswerOptions(IEnumerable<long> answerIds);
    IEnumerable<Question> GetQuestionsByQuizId(long quizId);

    // Methods for AmbitionLevel
    AmbitionLevel GetSuggestedAmbitionLevel(int totalScore);
    IEnumerable<AmbitionLevel> GetAllAmbitionLevelsWithDetails();
}