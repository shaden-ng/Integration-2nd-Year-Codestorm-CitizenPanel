using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user.role;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.user;

public class PanelMember : Candidate
{
    // public long Id { get; set; }
    // public string Username { get; set; }
    // public string Password { get; set; }
    // public string FirstName { get; set; }
    // public string LastName { get; set; }
    // public FullName FullName { get; set; }
    public string Email { get; set; }
    // public DateTime DateOfBirth { get; set; }
    // public Gender Gender { get; set; }
    public string Municipality { get; set; }
    public AccessCode AccessCode { get; set; }
    public Survey Survey { get; set; }
    public ICollection<Vote> Votes { get; set; }
    public long SurveyId { get; set; }

    public PanelMember()
    {
    }

    public PanelMember(long id, string firstName, string lastName, Gender gender, string email, string password, string municipality, DateTime dateOfBirth, AccessCode accessCode)
    {
        Id = id;
        Name.FirstName = firstName;
        Name.LastName = lastName;
        Gender = gender;
        Email = email;
        Password = password;
        Municipality = municipality;
        DateOfBirth = dateOfBirth;
        AccessCode = accessCode;
    }
}