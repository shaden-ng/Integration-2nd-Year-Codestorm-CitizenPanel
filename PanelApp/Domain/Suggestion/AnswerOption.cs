using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Suggestion;

public class AnswerOption
{
    public long Id { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string Description { get; set; }

    [StringLength(50, MinimumLength = 3)]
    public string Value { get; set; }
    [Range(0, 100)]
    public int Weight { get; set; }
}