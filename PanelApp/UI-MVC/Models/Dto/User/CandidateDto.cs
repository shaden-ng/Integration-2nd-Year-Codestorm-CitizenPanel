using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Util;

namespace PanelApp.UI.Web.Models.Dto.User;

public class CandidateDto
{
    public long Id { get; set; }
    
    [Required]
    public FullName Name { get; set; }
}