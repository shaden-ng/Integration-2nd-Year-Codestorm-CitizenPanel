namespace PanelApp.BL.Domain.meeting;

public class VoteOption
{
    public long Id { get; set; }
    public string Name { get; set; }
    public long Amount { get; set; }
    public Recommendation Recommendation { get; set; }
}