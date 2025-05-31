using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.Meeting;

public class Chart
{
    public long Id { get; set; }
    [Required]
    [StringLength(500)]
    public string Title { get; set; } 
    public List<ChartDataItem> DataItems { get; set; }
    // public RecommendationResult RecommendationResult { get; set; }
}