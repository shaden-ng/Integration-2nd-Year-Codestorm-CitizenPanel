namespace PanelApp.BL.Domain.Meeting;

public class File
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Path { get; set; }

    public Meeting Meeting { get; set; }
    public Step Step { get; set; }
}