using System.Collections.Generic;

namespace PanelApp.UI.Web.Models.Dto;

public class SuggestionDto
{
    public long Id { get; set; }
    public string Links { get; set; }
    public string Process { get; set; }
    public string Policy { get; set; }
    public decimal Budget { get; set; }
    public IEnumerable<PolicyDto> Policies { get; set; } = new List<PolicyDto>();
}
