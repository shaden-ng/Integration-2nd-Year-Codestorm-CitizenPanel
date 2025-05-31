using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Util;

public class Period
{
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public DateTime EndDate { get; set; }
}