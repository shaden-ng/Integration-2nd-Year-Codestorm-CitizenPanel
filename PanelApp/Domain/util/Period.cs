using PanelApp.BL.Domain.meeting;

namespace PanelApp.BL.Domain.util;

public class Period
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    public static bool ValidatePeriod(Period period, out List<string> errors)
    {
        errors = new List<string>();

        if (period.StartDate < DateTime.Today)
        {
            errors.Add("Start date cannot be in the past.");
        }

        if (period.EndDate < DateTime.Today)
        {
            errors.Add("End date cannot be in the past.");
        }

        if (period.StartDate >= period.EndDate)
        {
            errors.Add("Start date must be before the end date.");
        }

        return errors.Count == 0;
    }
}