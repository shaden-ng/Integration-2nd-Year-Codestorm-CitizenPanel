using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.suggestion;

public class Policy
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public long SuggestionId { get; set; }
    public Suggestion Suggestion { get; set; }

    public Policy()
    {
        CreatedAt = DateTime.Now;
    }

    public Policy(string name, string description, Admin createdBy, Suggestion suggestion)
    {
        Name = name;
        Description = description;
        IsActive = true;
        CreatedAt = DateTime.Now;
        Suggestion = suggestion;
        SuggestionId = suggestion.Id;
    }
}
