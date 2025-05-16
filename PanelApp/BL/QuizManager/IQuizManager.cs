using PanelApp.BL.Domain.suggestion;
using System.Collections.Generic;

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
    void DeleteAnswerOption(long optionId);
    
    // Quiz specific operations
    IEnumerable<AnswerOption> GetAnswerOptions(IEnumerable<long> answerIds);
    IEnumerable<Suggestion> GetAllSuggestions();
    Suggestion GetSuggestionById(long id);

    // Methods for AmbitionLevel
    AmbitionLevel GetSuggestedAmbitionLevel(int totalScore);
    IEnumerable<AmbitionLevel> GetAllAmbitionLevelsWithDetails();
}