using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.user.role;

namespace PanelApp.BL.Domain.user;

public class PanelMember: IRole
{
    public long Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public AccessCode AccessCode { get; set; }
    public Survey Survey { get; set; }
    public ICollection<Vote> Votes { get; set; }
    public long SurveyId { get; set; }
}