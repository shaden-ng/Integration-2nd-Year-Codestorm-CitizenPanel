using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.Dto;
public class ProcessPhaseDetailEditDto
{
    public int Id {get; set;} // Important for updating existing items, 0 for new items

    [Required(ErrorMessage = "Procesfase type is verplicht.")]
    public int ProcessPhaseTypeId { get; set; }

    [Required(ErrorMessage = "Beschrijving is verplicht.")]
    public string Description { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Geschat budget moet een positief getal zijn.")]
    public decimal EstimatedBudget { get; set; }
    public string PlatformFeatureLinks { get; set; }
}
