namespace PanelApp.UI.Web.Models.Dto;

public class PanelMemberDto
{
    public string Name { get; set; }

    public List<string> Characteristics { get; set; } = new List<string>();
}