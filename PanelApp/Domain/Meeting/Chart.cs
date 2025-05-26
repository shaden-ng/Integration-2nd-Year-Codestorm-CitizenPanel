using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.Meeting;

public class Chart
{
    public long Id { get; set; }
    public string Title { get; set; } 
    public List<ChartDataItem> DataItems { get; set; }
    // public RecommendationResult RecommendationResult { get; set; }
}