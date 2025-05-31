using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Suggestion;

public class ProcessPhaseType
{
    public int Id { get; set; }
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; }
    public int DisplayOrder { get; set; }
}
