using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.user;

public class PanelMember
{
    public long Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    //public string Email { get; set; }
    //public DateTime DateOfBirth { get; set; }
    //public int Age { get; }
    //public FullName Name { get; set; }
    //public Gender Gender { get; set; }
    //public string Municipality { get; set; }
    //public AccessCode AccessCode { get; set; } 
    //public string Criteria { get; set; }
    //public Survey Survey { get; set; }
    public ICollection<Vote> Votes { get; set; }
    //public long SurveyId { get; set; }
    public Panel Panel { get; set; }
    public Candidate Candidate { get; set; }

    public PanelMember()
    {
    }

    public PanelMember(long id, /*FullName name,*/ string lastName, Gender gender, string email, string password, string municipality, DateTime dateOfBirth)
    {
        Id = id;
        //Name = name;
        //Gender = gender;
        //Email = email;
        Password = password;
        //Municipality = municipality;
        //DateOfBirth = dateOfBirth;
    }
}