using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.util;

public class FullName
{
    public long Id { get; set; }
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }

    public override string ToString()
    {
        return FirstName + " " + LastName;
    }
}