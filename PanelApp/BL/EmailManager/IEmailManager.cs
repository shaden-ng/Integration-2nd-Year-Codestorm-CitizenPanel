using PanelApp.BL.Domain.Selection;

namespace PanelApp.BL.EmailManager;

public interface IEmailManager
{
    public Task SendEmail(string recipientEmail, Invitation invitation);
}
