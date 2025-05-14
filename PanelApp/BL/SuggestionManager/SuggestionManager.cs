using PanelApp.BL.Domain.suggestion;
using PanelApp.DAL.SuggestionRepository;

namespace PanelApp.BL.SuggestionManager;

public class SuggestionManager : ISuggestionManager
{
    private readonly ISuggestionRepository _suggestionRepository;
    
    public SuggestionManager(ISuggestionRepository suggestionRepository)
    {
        _suggestionRepository = suggestionRepository;
    }

    public Suggestion GetSuggestionById(long id)
    {
        return _suggestionRepository.GetSuggestionById(id);
    }

    public IEnumerable<Suggestion> GetAllSuggestions()
    {
        return _suggestionRepository.GetAllSuggestions();
    }

    public void AddSuggestion(Suggestion suggestion)
    {
        _suggestionRepository.CreateSuggestion(suggestion);
    }
}