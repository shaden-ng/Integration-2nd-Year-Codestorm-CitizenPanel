using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.Selection;

public class Invitation : IValidatableObject
{
    public long Id { get; set; }
    [StringLength(8)]
    public string SecurityCode { get; set; } = Guid.NewGuid().ToString("N").Substring(0,8).ToUpper();
    public string Url { get; set; }
    public byte[] QrCode { get; set; }
    public Period Period { get; set; }
    public Status Status { get; set; }

    public Panel Panel { get; set; }
    public Candidate Candidate { get; set; }
    
    // public bool IsValid()
    // {
    //     return Status == Status.ACTIVE && Period != null && Period.EndDate > Period.StartDate;
    // }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var results = new List<ValidationResult>();

        // Validate StartDate and EndDate
        if (Period != null)
        {
            if (Period.StartDate < DateTime.Today)
            {
                results.Add(new ValidationResult("Startdatum kan niet in het verleden liggen.",
                    [nameof(Period.StartDate)]));   
            }

            if (Period.EndDate < DateTime.Today)
            {
                results.Add(new ValidationResult("Einddatum kan niet in het verleden liggen.",
                    [nameof(Period.EndDate)]));
            }

            if (Period.StartDate >= Period.EndDate)
            {
                results.Add(new ValidationResult("De startdatum moet voor de einddatum liggen.", 
                    [nameof(Period.StartDate), nameof(Period.EndDate)]));
            }
        }

        return results;
    }
}