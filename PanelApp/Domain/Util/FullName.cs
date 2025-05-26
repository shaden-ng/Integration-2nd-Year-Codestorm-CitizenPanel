using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Util;

public class FullName
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }

    public override string ToString()
    {
        return FirstName + " " + LastName;
    }
}