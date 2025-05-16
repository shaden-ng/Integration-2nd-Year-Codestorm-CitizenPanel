namespace PanelApp.BL.Domain.suggestion;

public class ProcessPhaseType
{
    public int Id { get; set; }
    public string Name { get; set; } // e.g., "Rekruteren van deelnemers"
    public int DisplayOrder { get; set; } // For consistent ordering
}
