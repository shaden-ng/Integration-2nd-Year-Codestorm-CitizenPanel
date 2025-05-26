using PanelApp.BL.Domain.Selection;
using System.Threading.Tasks;

namespace PanelApp.BL.EmailManager;

public interface IEmailManager
{
    public Task SendEmail(string recipientEmail, Invitation invitation);
    Task SendEmailAsync(string recipientEmail, string subject, string body);
}
