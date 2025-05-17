namespace PanelApp.BL.Domain.selection;

public class LotteryGroup
{
    public Dictionary<string, string> Criteria { get; set; } = new();
    public double Percentage { get; set; }
}