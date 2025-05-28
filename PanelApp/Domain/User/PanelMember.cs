using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;
using PanelApp.BL.Domain.User.Role;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.User;

public class PanelMember: Candidate, IRole
{
    // public long Id { get; set; }
    // public string Username { get; set; }
    // public string Password { get; set; }
    
    [StringLength(50, MinimumLength = 3)]
    // public string Email { get; set; }
    // //public DateTime DateOfBirth { get; set; }
    // public int Age { get; }
    //public FullName Name { get; set; }
    //public Gender Gender { get; set; }
    //public string Municipality { get; set; }
    // public AccessCode AccessCode { get; set; }
    // public string SecurityCode { get; set; }
    public string Criteria { get; set; }
    public Survey Survey { get; set; }
    public ICollection<Vote> Votes { get; set; }
    //public long SurveyId { get; set; }
    public Panel Panel { get; set; }
    public Candidate Candidate { get; set; }

    public PanelMember()
    {
    }

    public PanelMember(long id, FullName name, string lastName, string email, string password,
        string municipality, DateTime dateOfBirth)
    {
        Id = id;
        //Name = name;
        //Gender = gender;
        Email = email;
        Password = password;
        //Municipality = municipality;
        //DateOfBirth = dateOfBirth;
    }
}