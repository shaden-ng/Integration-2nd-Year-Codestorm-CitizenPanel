using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Meeting;

public class File
{
    public long Id { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; }
    public string Path { get; set; }

    public Meeting Meeting { get; set; }
    public Step Step { get; set; }
}