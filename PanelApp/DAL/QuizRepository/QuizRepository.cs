using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.util;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.QuizRepository;

public class QuizRepository : IQuizRepository
{
    private readonly PanelAppDbContext _context;
    
    public QuizRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    public IEnumerable<Question> ReadAllQuestions()
    {
        return _context.Questions.Include(q => q.Options).ToList();
    }

    public IEnumerable<AnswerOption> ReadAllAnswerOptions(IEnumerable<long> answerIds)
    {
        return _context.AnswerOptions.Where(a => answerIds.Contains(a.Id)).ToList();
    }

    public Suggestion ReadSuggestionByWeight(int totalWeight)
    {
        return _context.Suggestions
            .Where(s => s.Budget <= totalWeight)
            .AsEnumerable()
            .OrderByDescending(s => s.Budget)
            .FirstOrDefault();
    }
}