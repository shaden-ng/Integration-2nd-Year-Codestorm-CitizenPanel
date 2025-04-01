using Resend;

namespace PanelApp.BL;

public class EmailManager : IEmailManager
{
    private readonly IResend _resend;

    public EmailManager(IResend resend)
    {
        _resend = resend;
    }
    
    public async Task Execute(string recipientEmail, string subject, string message)
    {
        var email = new EmailMessage
        {
            To = recipientEmail,
            Subject = subject,
            From = "info@codestorm.be",
            HtmlBody = message
        };
        await _resend.EmailSendAsync(email);
    }
}
