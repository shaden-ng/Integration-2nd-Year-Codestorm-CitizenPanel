using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.ViewModel.Selection;

public class ContactViewModel
{
    [Required(ErrorMessage = "Naam is verplicht.")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Onderwerp is verplicht.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Onderwerp kan niet meer dan 50 en minder dan 3 karakters zijn.")]
    public string Subject { get; set; }
    [Required(ErrorMessage = "Bericht is verplicht.")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Bericht kan niet meer dan 500 en minder dan 3 karakters zijn.")]
    public string Message { get; set; }
    [Required(ErrorMessage = "E-mailadres is verplicht.")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Voer een geldig e-mailadres in.")]
    public string Email { get; set; }
}