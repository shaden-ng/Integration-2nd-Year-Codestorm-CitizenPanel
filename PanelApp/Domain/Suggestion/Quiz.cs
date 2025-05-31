using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Suggestion;

namespace PanelApp.BL.Domain.Suggestion;

public class Quiz
{
    public long Id { get; set; }
    
    [StringLength(50, MinimumLength = 3)]
    public string Title { get; set; } 
    
    [StringLength(500, MinimumLength = 3)]
    public string Description { get; set; } 
    public int TotalWeight { get; set; }
    
    public ICollection<Question> Questions { get; set; }


    public Quiz()
    {
        Questions = new List<Question>();
        Title = string.Empty; 
        Description = string.Empty; 
    }
    
    public Quiz(long id, string title, string description, int totalWeight, List<Question> questions) // Updated constructor
    {
        Id = id;
        Title = title; 
        Description = description; 
        TotalWeight = totalWeight;
        Questions = questions;
    }
}