using PanelApp.BL.Domain.suggestion;

namespace PanelApp.BL.SuggestionManager;

public interface ISuggestionManager
{
    Suggestion GetSuggestionById(long id);
    IEnumerable<Suggestion> GetAllSuggestions();

    void AddSuggestion(Suggestion suggestion);
    void UpdateSuggestion(Suggestion suggestion);
    void DeleteSuggestion(long id);
}