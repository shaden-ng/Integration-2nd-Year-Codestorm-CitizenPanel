using PanelApp.BL.Domain.Selection;
using PanelApp.BL.EmailManager;
using Resend;

namespace PanelApp.BL.EmailManager;

public class EmailManager : IEmailManager
{
    private readonly IResend _resend;

    public EmailManager(IResend resend)
    {
        _resend = resend;
    }
    
    private async Task Execute(string recipientEmail, string subject, string message)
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

    public async Task SendEmail(string recipientEmail, Invitation invitation)
    {
        string htmlMessage = $@"
     <html>
     <body>
         <h3>Your Invitation</h3>
         <p>Click the link below to access your invitation:</p>
         <a href='{invitation.Url}'>Go to Invitation</a>
         <p><strong>Security Code:</strong> {invitation.SecurityCode}</p>
         <h4>QR Code:</h4>
         <img src='data:image/png;base64,{Convert.ToBase64String(invitation.QrCode)}' alt='QR Code' />
     </body>
     </html>";
        
        // var recipientEmail = "partybeast690@gmail.com"; //TODO vervang door emails uit de database en niet hardcoded
        var subject = "";
        await Execute(recipientEmail, subject, htmlMessage);

    }

    public async Task SendEmailAsync(string recipientEmail, string subject, string body)
    {
        await Execute(recipientEmail, subject, body);
    }
}
