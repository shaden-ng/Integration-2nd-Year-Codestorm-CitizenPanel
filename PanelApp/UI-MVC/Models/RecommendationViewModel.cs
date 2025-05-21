using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.util;

namespace PanelApp.UI.Web.Models;

public class RecommendationViewModel
{
    public long Id { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Title { get; set; }
    [Required]
    [StringLength(300, MinimumLength = 2)]
    public string Description { get; set; }
    public Period Period { get; set; } 
    public long PanelPageId { get; set; }
    public long PanelId { get; set; }
    public bool IsPublic { get; set; }
    public bool IsExecuted { get; set; }
    public string Explanation { get; set; }
}