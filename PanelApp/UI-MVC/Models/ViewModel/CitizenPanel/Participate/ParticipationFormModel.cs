using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.ViewModel.CitizenPanel.Participate;

public class ParticipationFormModel
{
    public string Code { get; set; }

    [Required(ErrorMessage = "Voornaam is verplicht.")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Achternaam is verplicht.")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "E-mail is verplicht.")]
    [EmailAddress(ErrorMessage = "Ongeldig e-mailadres.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Telefoonnummer is verplicht.")]
    [Phone(ErrorMessage = "Ongeldig telefoonnummer.")]
    public string PhoneNumber { get; set; }

    [Required(ErrorMessage = "Adres is verplicht.")]
    public string Address { get; set; }

    public string AdditionalCriteria { get; set; }
}