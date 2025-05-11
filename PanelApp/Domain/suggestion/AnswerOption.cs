using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.suggestion;

public class AnswerOption
{
    public long Id { get; set; }
    [Required]
    public string Description { get; set; }
    [Range(0, 100)]
    public int Weight { get; set; }
}