namespace PanelApp.BL.Domain.meeting;

public class File
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Content { get; set; }
    public string Path { get; set; }

    public Meeting Meeting { get; set; }
}