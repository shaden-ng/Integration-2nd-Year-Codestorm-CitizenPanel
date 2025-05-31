using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.Dto.Suggestion.AmbitionLevel
{
    public class AmbitionLevelCreateDto : IValidatableObject
    {
        [Required(ErrorMessage = "Naam is verplicht.")]
        public string Name { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Minimale score moet een positief getal zijn.")]
        public int MinScore { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Maximale score moet een positief getal zijn.")]
        public int MaxScore { get; set; }

        public List<ProcessPhaseDetailCreateDto> PhaseDetails { get; set; } = new List<ProcessPhaseDetailCreateDto>();
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            List<ValidationResult> errors = new List<ValidationResult>();
            if (MaxScore < MinScore)
            {
                string errorMessage = "Maximum score moet boven minimum score liggen";
                errors.Add(new ValidationResult(errorMessage, new string[]{"Birthdate"}));
            }
            return errors;
        }

    }
}
