using System.ComponentModel.DataAnnotations.Schema;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Invitation
{
    public int Id { get; set; }
    public string SecurityCode { get; set; } = Guid.NewGuid().ToString("N").Substring(0,8).ToUpper();
    public string Url { get; set; }
    public byte[] QrCode { get; set; }
    public Period Period { get; set; }
    public Status Status { get; set; }
    
    // Relations
    public Panel Panel { get; set; }
    public Candidate Candidate { get; set; }
    public Lottery Lottery { get; set; }
    
    // Foreign keys
    public int CandidateId { get; set; }
    public int PanelId { get; set; }
    public int LotteryId { get; set; }
    
    
    
    // Controle of de uitnodiging nog geldig is
    public bool IsValid()
    {
        return Status == Status.ACTIVE && Period != null && Period.EndDate > DateTime.UtcNow;
    }    
        
}