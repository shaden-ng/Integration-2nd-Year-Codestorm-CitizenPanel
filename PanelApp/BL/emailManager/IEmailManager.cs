using PanelApp.BL.Domain.selection;

namespace PanelApp.BL;

public interface IEmailManager
{
    public Task SendEmail(string recipientEmail, Invitation invitation);
}
