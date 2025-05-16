using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.Dto;
public class AmbitionLevelEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Naam is verplicht.")]
    public string Name { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Minimale score moet een positief getal zijn.")]
    public int MinScore { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Maximale score moet een positief getal zijn.")]
    // TODO: Add custom validation to ensure MaxScore >= MinScore
    public int MaxScore { get; set; }

    public List<ProcessPhaseDetailEditDto> PhaseDetails { get; set; } = new List<ProcessPhaseDetailEditDto>();
}
