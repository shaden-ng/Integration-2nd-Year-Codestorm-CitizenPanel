using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.meeting;

public class Meeting
{
    public Appointment Appointment { get; set; }
    public Timeline Timeline { get; set; }
}