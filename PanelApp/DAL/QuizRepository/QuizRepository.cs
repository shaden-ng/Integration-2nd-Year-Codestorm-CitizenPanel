using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.QuizRepository;

public class QuizRepository : IQuizRepository
{
    private readonly PanelAppDbContext _context;
    
    public QuizRepository(PanelAppDbContext context)
    {
        _context = context;
    }

    // Question CRUD
    public IEnumerable<Question> ReadAllQuestions()
    {
        return _context.Questions.Include(q => q.Options).ToList();
    }

    public Question ReadQuestionById(long id)
    {
        return _context.Questions
            .Include(q => q.Options)
            .FirstOrDefault(q => q.Id == id);
    }

    public Question CreateQuestion(Question entity)
    {
        _context.Questions.Add(entity);
        _context.SaveChanges();
        return entity;
    }

    public void UpdateQuestion(Question entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
        _context.SaveChanges();
    }

    public void DeleteQuestion(long id)
    {
        var entity = _context.Questions.Find(id);
        if (entity != null)
        {
            _context.Questions.Remove(entity);
            _context.SaveChanges();
        }
    }

    // AnswerOption CRUD
    public IEnumerable<AnswerOption> ReadAllAnswerOptions()
    {
        return _context.AnswerOptions.ToList();
    }

    public AnswerOption ReadAnswerOptionById(long id)
    {
        return _context.AnswerOptions.Find(id);
    }

    public IEnumerable<AnswerOption> ReadAnswerOptionsByIds(IEnumerable<long> ids)
    {
        return _context.AnswerOptions.Where(a => ids.Contains(a.Id)).ToList();
    }

    public AnswerOption CreateAnswerOption(AnswerOption option)
    {
        _context.AnswerOptions.Add(option);
        _context.SaveChanges();
        return option;
    }

    public void UpdateAnswerOption(AnswerOption option)
    {
        _context.Entry(option).State = EntityState.Modified;
        _context.SaveChanges();
    }

    public void DeleteAnswerOption(long id)
    {
        var entity = _context.AnswerOptions.Find(id);
        if (entity != null)
        {
            _context.AnswerOptions.Remove(entity);
            _context.SaveChanges();
        }
    }

    public Quiz ReadQuiz(long quizId)
    {
        var quiz = _context.Quizzes
                            .Include(q => q.Questions)
                            .ThenInclude(qt => qt.Options)
                            .FirstOrDefault(q => q.Id == quizId);
        return quiz; 
    }
    
    public IEnumerable<Quiz> ReadAllQuizzes()
    {
        return _context.Quizzes
                      .Include(q => q.Questions)
                      .ThenInclude(qt => qt.Options)
                      .ToList();
    }

    public IEnumerable<Question> ReadQuestionsByQuizId(long quizId)
    {
        return _context.Questions
                      .Include(q => q.Options)
                      .Where(q => q.QuizId == quizId)
                      .ToList();
    }
}