using System.ComponentModel.DataAnnotations;

namespace PanelApp.UI.Web.Models.Dto;

public class CitizenCharacteristicDto
{
    [Required]
    public string CharacteristicKey { get; set; }
    [Required]
    public string CharacteristicValue { get; set; }
}