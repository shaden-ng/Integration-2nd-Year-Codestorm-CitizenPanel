using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.User.Role;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.User;

public class PlanningGroupMember: IRole, IAccountDetails
{
    public long Id { get; set; }
    [StringLength(50, MinimumLength = 3)]
    public string PlanningRole { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    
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
    }}