using PanelApp.BL.Domain.suggestion;

namespace PanelApp.BL.QuizManager;

public interface IQuizManager
{
    // Question management
    IEnumerable<Question> GetAllQuestions();
    Question GetQuestionById(long questionId);
    Question CreateQuestion(Question question);
    void UpdateQuestion(Question question);
    void DeleteQuestion(long questionId);
    
    // Quiz specific operations
    IEnumerable<AnswerOption> GetAnswerOptions(IEnumerable<long> answerIds);

    // Methods for AmbitionLevel
    AmbitionLevel GetSuggestedAmbitionLevel(int totalScore);
    IEnumerable<AmbitionLevel> GetAllAmbitionLevelsWithDetails();
}