using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Util;

namespace PanelApp.UI.Web.Models.ViewModel.Meeting;

using System.ComponentModel.DataAnnotations;

public class TimelineViewModel
{
    public long Id { get; set; }
    public long PanelPageId { get; set; }

    [Required(ErrorMessage = "Titel is verplicht.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Titel moet tussen de 3 en 100 karakters bevatten.")]
    public string Title { get; set; }

    public PeriodTimeline Period { get; set; }
    public List<StepViewModel> Steps { get; set; }
}
