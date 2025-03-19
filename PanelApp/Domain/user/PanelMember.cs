using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;

namespace PanelApp.BL.Domain.user;

public class PanelMember: IRole
{
    public long Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public AccessCode AccessCode { get; set; }
    public Survey Survey { get; set; }
    public ICollection<Vote> Votes { get; set; }
    public int SurveyId { get; set; }
}