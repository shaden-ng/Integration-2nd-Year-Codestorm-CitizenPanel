using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.suggestion;
using PanelApp.BL.Domain.user.role;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.user;

public class Admin: IRole, IAccountDetails, ITenanted
{
    public string Username { get; set; }
    public string Password { get; set; }
    public long Id { get; set; }
    public ICollection<Question> Questions { get; set; }
    public ICollection<Suggestion> Suggestions { get; set; }
    [Required]
    public AdminPlatform AdminPlatform { get; set; }

    public FullName Name { get; set; }
    public Gender Gender { get; set; }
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

    public string TenantId { get; set; }
}