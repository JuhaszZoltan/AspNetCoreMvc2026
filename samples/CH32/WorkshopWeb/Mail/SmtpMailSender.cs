using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace WorkshopWeb.Mail;

// 20.1: a valódi levélküldő.
public class SmtpMailSender(IOptions<MailOptions> options) : IMailSender
{
    public async Task SendAsync(string recipient, string? replyTo, string subject, string body,
        CancellationToken cancellationToken)
    {
        MailOptions mail = options.Value;
        using MimeMessage message = CreateMessage(mail.From, recipient, replyTo, subject, body);
        // Az alapérték két perc: egy néma szerver addig fogná a sort.
        using SmtpClient client = new() { Timeout = 15_000 };

        // Jelszót csak titkosított kapcsolaton küldünk.
        SecureSocketOptions security = mail switch
        {
            { User: null } => SecureSocketOptions.Auto,
            { Port: 465 } => SecureSocketOptions.SslOnConnect,
            _ => SecureSocketOptions.StartTls
        };
        await client.ConnectAsync(mail.Host!, mail.Port, security, cancellationToken);
        if (mail.User is not null)
        {
            await client.AuthenticateAsync(
                mail.User, mail.Password ?? "", cancellationToken);
        }
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }

    public static MimeMessage CreateMessage(
        string from, string recipient, string? replyTo, string subject, string body)
    {
        MimeMessage message = new();
        message.From.Add(new MailboxAddress("Korong Kézművesház", MailboxAddress.Parse(from).Address));
        message.To.Add(MailboxAddress.Parse(recipient));
        if (replyTo is not null)
        {
            message.ReplyTo.Add(MailboxAddress.Parse(replyTo));
        }
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };
        return message;
    }
}
