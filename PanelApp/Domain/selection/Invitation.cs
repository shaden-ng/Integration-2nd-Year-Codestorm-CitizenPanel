using System.ComponentModel.DataAnnotations.Schema;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Invitation
{
    public long Id { get; set; }
    public string SecurityCode { get; set; } = Guid.NewGuid().ToString("N").Substring(0,8).ToUpper();
    public string Url { get; set; }
    public byte[] QrCode { get; set; }
    public Period Period { get; set; }
    public Status Status { get; set; }

    public Panel Panel { get; set; }
    public Candidate Candidate { get; set; }
    public Lottery Lottery { get; set; }

    public long CandidateId { get; set; }
    public long PanelId { get; set; }
    public long LotteryId { get; set; }
    
    
    public bool IsValid()
    {
        return Status == Status.ACTIVE && Period != null && Period.EndDate > DateTime.UtcNow;
    }    
        
}