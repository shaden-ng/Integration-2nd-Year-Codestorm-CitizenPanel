using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Invitation
{
    public int Id { get; set; }
    public string InvitationCode { get; set; } = Guid.NewGuid().ToString();
    public Period Period { get; set; }
    public string CodeQr { get; set; }
    public Status Status { get; set; }
    
    // Relations
    public Panel Panel { get; set; }
    public Candidate Candidate { get; set; }
    public Lottery Lottery { get; set; }
    
    // Foreign keys
    public int CandidateId { get; set; }
    public int PanelId { get; set; }
    
    
    
    // Controle of de uitnodiging nog geldig is
    public bool IsValid()
    {
        return Status == Status.ACTIVE && Period != null && Period.EndDate > DateTime.UtcNow;
    }    
        
}