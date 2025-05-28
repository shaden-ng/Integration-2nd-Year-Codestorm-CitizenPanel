using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.ViewModel.CitizenPanel.Participate;

public class ParticipateViewModel
{
    [Required]
    public bool WantsToParticipate { get; set; }
    [Required]
    [StringLength(8)]
    public string SecurityCode { get; set; }
}