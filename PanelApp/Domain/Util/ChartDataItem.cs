using System.ComponentModel.DataAnnotations;

namespace PanelApp.BL.Domain.Util;

public class ChartDataItem
{
    public int Id { get; set; }
    [StringLength(50, MinimumLength = 3)]
    public string Label { get; set; } 
    public double Value { get; set; } 
}