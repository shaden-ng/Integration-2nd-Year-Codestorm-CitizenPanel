using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using PanelApp.UI.Web.Models.Dto; // This using is for ProcessPhaseDetailCreateDto

namespace PanelApp.UI.Web.Models.Dto
{
    public class AmbitionLevelCreateDto
    {
        [Required(ErrorMessage = "Naam is verplicht.")]
        public string Name { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Minimale score moet een positief getal zijn.")]
        public int MinScore { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Maximale score moet een positief getal zijn.")]
        // TODO: Add custom validation to ensure MaxScore >= MinScore
        public int MaxScore { get; set; }

        public List<ProcessPhaseDetailCreateDto> PhaseDetails { get; set; } = new List<ProcessPhaseDetailCreateDto>();
    }
}
