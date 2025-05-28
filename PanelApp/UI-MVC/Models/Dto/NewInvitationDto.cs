using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Util;

namespace PanelApp.UI.Web.Models.Dto;

public class NewInvitationDto
{
    [Required]
    public long CandidateAmount { get; set; }
    [Required]
    public Period Period { get; set; }
    [Required]
    public string KnownCharacteristic { get; set; }
}