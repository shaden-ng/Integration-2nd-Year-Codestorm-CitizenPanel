using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Suggestion;
public class AnswerOption
{
    public long Id { get; set; }
    [Required]
    public string Description { get; set; }
    
    public string Value { get; set; }
    [Range(0, 100)]
    public int Weight { get; set; }
}