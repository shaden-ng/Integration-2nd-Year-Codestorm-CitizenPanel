using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Selection;

public class Contact
{
    public long Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Onderwerp kan niet meer dan 30 en minder dan 3 karakters zijn.")]
    public string Subject { get; set; }
    [Required]
    [StringLength(300, MinimumLength = 3, ErrorMessage = "Bericht kan niet meer dan 300 en minder dan 3 karakters zijn.")]
    public string Message { get; set; }
    [Required]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Voer een geldig e-mailadres in.")]
    public string Email { get; set; }
}