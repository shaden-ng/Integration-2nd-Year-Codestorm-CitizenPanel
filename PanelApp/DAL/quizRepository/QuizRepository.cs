using System.IO.Enumeration;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.suggestion;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.quizRepository;

public class QuizRepository : IQuizRepository
{
    private readonly PanelAppDbContext _context;

    public QuizRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    
    public Quiz ReadQuiz(long id)
    {
        return _context.Quizs.Find(id);
    }

    public Suggestion ReadSuggestion(long id)
    {
        return _context.Suggestions.Find(id);
    }

    public Quiz ReadQuizWithQuestionsAndAnswers(long id)
    {
        return _context.Quizs
            .Include(q => q.Questions)
            .ThenInclude(q => q.Answers)
            .FirstOrDefault(q => q.Id == id);
    }

    public Question ReadQuestion(long id)
    {
        return _context.Questions.Find(id);
    }



}