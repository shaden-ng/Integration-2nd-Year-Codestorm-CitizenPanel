namespace PanelApp.BL.Domain.Util;

//deze aanpassen? => period nullable maken?
public class PeriodTimeline
{
    public long Id { get; set; }    
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}