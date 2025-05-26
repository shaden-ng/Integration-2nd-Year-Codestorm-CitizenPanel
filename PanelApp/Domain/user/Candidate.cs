using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user.role;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.user;

public class Candidate : IRole, IAccountDetails
{
    public long Id { get; set; }

    public FullName Name { get; set; }
    public string Email { get; set; }
    // public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Municipality { get; set; }
    // public AccessCode AccessCode { get; set; }
    public string SecurityCode { get; set; }
    public ICollection<Invitation> Invitations { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    
    // public ICollection<Criteria> CandidateCriterias { get; set; }
    public int Age => CalculateAge();
    public ICollection<CitizenCharacteristic> Characteristics { get; set; } = new List<CitizenCharacteristic>();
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