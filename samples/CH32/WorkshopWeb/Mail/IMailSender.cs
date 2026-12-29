namespace WorkshopWeb.Mail;

// 20.1: a levélküldés felülete; a Program.cs dönti el, melyik változat fut.
public interface IMailSender
{
    Task SendAsync(string recipient, string? replyTo, string subject, string body,
        CancellationToken cancellationToken);
}
