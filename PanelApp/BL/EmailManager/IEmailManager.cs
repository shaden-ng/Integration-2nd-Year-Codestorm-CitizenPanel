using PanelApp.BL.Domain.selection;

namespace PanelApp.BL.EmailManager;

public interface IEmailManager
{
    public Task SendEmail(string recipientEmail, Invitation invitation);
}
