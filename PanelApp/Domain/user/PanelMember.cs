using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;

namespace PanelApp.BL.Domain.user;

public class PanelMember
{
    public int Id { get; set; }
    public AccesCode AccesCode { get; set; }
    public Survey Survey { get; set; }
    public ICollection<Vote> Votes { get; set; }
}