using Microsoft.Extensions.Options;
using MimeKit;

namespace WorkshopWeb.Mail;

// 20.1: a fájlba író levélküldő.
// Fejlesztéshez: a levél .eml fájl lesz, bármelyik levelezőprogram megnyitja.
public class FileMailSender(
    IOptions<MailOptions> options, IWebHostEnvironment environment,
    ILogger<FileMailSender> logger) : IMailSender
{
    public async Task SendAsync(string recipient, string? replyTo, string subject, string body,
        CancellationToken cancellationToken)
    {
        string folder = Path.Combine(environment.ContentRootPath, options.Value.Folder);
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, $"{DateTime.Now:yyyyMMdd-HHmmss-fff}.eml");
        using MimeMessage message = SmtpMailSender.CreateMessage(
            options.Value.From, recipient, replyTo, subject, body);
        await message.WriteToAsync(path, cancellationToken);
        logger.LogInformation("Levél fájlba írva: {Path}", path);
    }
}
