using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.meeting;
using PanelApp.BL.Domain.util;

namespace PanelApp.UI.Web.Models;

public class NewPanelPageViewModel
{
    public long PanelId { get; set; }
    public string PanelName { get; set; }
    public string PanelDescription { get; set; }
    public Status Status { get; set; }
    public long PanelPageId { get; set; }
}