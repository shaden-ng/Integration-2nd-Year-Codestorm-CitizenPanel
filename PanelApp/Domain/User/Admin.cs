using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Suggestion;
using PanelApp.BL.Domain.User.Role;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.User;

public class Admin: IRole, IAccountDetails
{
    public long Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    // [Required]
    public AdminPlatform AdminPlatform { get; set; }

    public FullName Name { get; set; }
    // public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
    public int Age => CalculateAge();
    
    private int CalculateAge()
    {
        var today = DateTime.Today;
        int age = today.Year - DateOfBirth.Year;
        if (DateOfBirth.Date > today.AddYears(-age)) 
        {
            age--;
        }
        return age;
    }
    
}