using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.Dto.Suggestion;
public class ProcessPhaseDetailCreateDto
{
    [Required(ErrorMessage = "Procesfase type is verplicht.")]
    public int ProcessPhaseTypeId { get; set; }

    [Required(ErrorMessage = "Beschrijving is verplicht.")]
    public string Description { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Geschat budget moet een positief getal zijn.")]
    public decimal EstimatedBudget { get; set; }
    public string PlatformFeatureLinks { get; set; }
}
