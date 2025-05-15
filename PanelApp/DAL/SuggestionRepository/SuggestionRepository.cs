using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.suggestion;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.SuggestionRepository;

public class SuggestionRepository : ISuggestionRepository
{
    private readonly PanelAppDbContext _context;
    public SuggestionRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    public Suggestion GetSuggestionById(long id)
    {
        return _context.Suggestions
            .Include(s => s.Admin)
            .Include(s => s.Quiz)
            .Include(s => s.Policies)
            .FirstOrDefault(s => s.Id == id);
    }

    public IEnumerable<Suggestion> GetAllSuggestions()
    {
        return _context.Suggestions
            .Include(s => s.Admin)
            .Include(s => s.Quiz)
            .Include(s => s.Policies)
            .ToList();
    }

    public void CreateSuggestion(Suggestion suggestion)
    {
        _context.Suggestions.Add(suggestion);
        _context.SaveChanges();
    }
    
    public void UpdateSuggestion(Suggestion suggestion)
    {
        _context.Suggestions.Update(suggestion);
        _context.SaveChanges();
    }
    
    public void DeleteSuggestion(long id)
    {
        var suggestion = _context.Suggestions.Find(id);
        if (suggestion != null)
        {
            _context.Suggestions.Remove(suggestion);
            _context.SaveChanges();
        }
    }
}