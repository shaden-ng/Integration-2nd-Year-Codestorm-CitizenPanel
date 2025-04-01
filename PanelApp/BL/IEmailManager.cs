namespace PanelApp.BL;

public interface IEmailManager
{
    // public Task SendEmail(string recipientEmail, string subject, string message);
    public Task Execute(string recipientEmail, string subject, string htmlMessage);
}
