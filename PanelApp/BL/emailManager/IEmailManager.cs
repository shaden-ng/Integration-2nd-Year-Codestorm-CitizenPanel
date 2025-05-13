using PanelApp.BL.Domain.selection;

namespace PanelApp.BL.Emailmanager;

public interface IEmailManager
{
    public Task SendEmail(string recipientEmail, Invitation invitation);
}
