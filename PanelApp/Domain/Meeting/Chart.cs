using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.meeting;

public class Chart
{
    public long Id { get; set; }
    public string Title { get; set; } 
    public List<ChartDataItem> DataItems { get; set; }
    // public RecommendationResult RecommendationResult { get; set; }
}