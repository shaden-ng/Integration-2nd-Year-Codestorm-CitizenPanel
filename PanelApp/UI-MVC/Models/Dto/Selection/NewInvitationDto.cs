using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Util;

namespace PanelApp.UI.Web.Models.Dto.Selection;

public class NewInvitationDto
{
    [Required]
    public long CandidateAmount { get; set; }
    [Required]
    public Period Period { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string KnownCharacteristic { get; set; } = "NaN";
}