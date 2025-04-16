using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.meeting;

public class Chart
{
    public long Id { get; set; }
    public string Title { get; set; } // Titel van de chart (optioneel)
    public List<ChartDataItem> DataItems { get; set; } // Lijst van gegevens (labels en waarden)
    // public Recommendation Recommendation { get; set; }
}