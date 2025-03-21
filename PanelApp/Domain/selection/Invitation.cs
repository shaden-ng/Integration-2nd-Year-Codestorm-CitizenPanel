using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.selection;

public class Invitation : IValidatableObject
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
    
    /*public long PanelId { get; set; }
    public long CandidateId { get; set; }*/
    public long LotteryId { get; set; } //Cannot remove LotteryId until Lottery logic/manager is added.
    
    
    public bool IsValid()
    {
        return Status == Status.ACTIVE && Period != null && Period.EndDate > DateTime.UtcNow;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var results = new List<ValidationResult>();

        // Validate StartDate and EndDate
        if (Period != null)
        {
            if (Period.StartDate < DateTime.Today)
            {
                results.Add(new ValidationResult("Start date cannot be in the past.",
                    [nameof(Period.StartDate)]));
            }

            if (Period.EndDate < DateTime.Today)
            {
                results.Add(new ValidationResult("End date cannot be in the past.",
                    [nameof(Period.EndDate)]));
            }

            if (Period.StartDate >= Period.EndDate)
            {
                results.Add(new ValidationResult("Start date must be before the end date.", 
                    [nameof(Period.StartDate), nameof(Period.EndDate)]));
            }
        }
        else
        {
            results.Add(new ValidationResult("Period is required.",
                [nameof(Period)]));
        }

        return results;
    }
}