using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.ViewModel.CitizenPanel.Participate;

public class SecurityCheckViewModel
{
    [Required]
    [StringLength(8)]
    public string SecurityCode{ get; set; }
}