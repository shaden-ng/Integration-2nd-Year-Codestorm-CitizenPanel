using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.citizenpanel;

public class OrganizationAdmin
{
    public Period Period { get; set; }
    [Key]
    [Required]
    public Admin Admin { get; set; }
    [Key]
    [Required]
    public Organization Organization { get; set; }
}