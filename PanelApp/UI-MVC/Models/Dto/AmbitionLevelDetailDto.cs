namespace PanelApp.UI.Web.Models.Dto;

public class AmbitionLevelDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int MinScore { get; set; }
    public int MaxScore { get; set; }
    public int PhaseDetailsCount { get; set; } // For consistency if used in views like Delete
    public List<ProcessPhaseDetailDto> PhaseDetails { get; set; } = new List<ProcessPhaseDetailDto>();
}

