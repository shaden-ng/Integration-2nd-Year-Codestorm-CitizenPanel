using PanelApp.BL.Domain.suggestion;

namespace PanelApp.DAL.SuggestionRepository;

public interface ISuggestionRepository
{
    Suggestion GetSuggestionById(long id);
    IEnumerable<Suggestion> GetAllSuggestions();
    void CreateSuggestion(Suggestion suggestion);
}