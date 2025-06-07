using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Selection;

public class Contact
{
    public long Id { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Naam kan niet meer dan 50 en minder dan 3 karakters zijn.")]
    public string Name { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Onderwerp kan niet meer dan 50 en minder dan 3 karakters zijn.")]
    public string Subject { get; set; }
    [Required]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Bericht kan niet meer dan 500 en minder dan 3 karakters zijn.")]
    public string Message { get; set; }
    [Required]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Voer een geldig e-mailadres in.")]
    public string Email { get; set; }
}