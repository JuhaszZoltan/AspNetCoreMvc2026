using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.Monitoring;

namespace WorkshopWeb.Mail;

// 20.3: egyszerre egy levelet küld el; több példányban is futhat.
public class OutboxSender(
    ApplicationDbContext context, IMailSender mailSender, TimeProvider time,
    ILogger<OutboxSender> logger)
{
    public const int MaxAttempts = 8;

    // A soron következő levél. false, ha most nincs mit küldeni.
    public async Task<bool> SendNextAsync(CancellationToken cancellationToken = default)
    {
        return await context.InTransactionAsync(() => TrySendNextAsync(cancellationToken));
    }

    private async Task<bool> TrySendNextAsync(CancellationToken cancellationToken)
    {
        DateTime now = time.GetLocalNow().DateTime;
        // UPDLOCK: a levél a tranzakció végéig a miénk.
        // READPAST: amit másik példány fog, azt nem várjuk meg, hanem átlépjük.
        OutboxMessage? message = await context.OutboxMessages
            .FromSql($"""
                SELECT TOP (1) * FROM OutboxMessages WITH (UPDLOCK, READPAST)
                WHERE SentAt IS NULL AND Attempts < {MaxAttempts}
                    AND NextAttemptAt <= {now}
                ORDER BY NextAttemptAt
                """)
            .FirstOrDefaultAsync(cancellationToken);
        if (message is null)
        {
            return false;
        }

        using Activity? activity = AppTelemetry.Source.StartActivity("Levélküldés");
        activity?.SetTag("mail.id", message.Id);
        try
        {
            await mailSender.SendAsync(message.Recipient, message.ReplyTo,
                message.Subject, message.Body ?? "", cancellationToken);
            message.SentAt = now;
            message.Body = null;
            AppTelemetry.Mails.Add(1, new KeyValuePair<string, object?>("result", "sent"));
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            message.Attempts++;
            // 2, 4, 8, 16 … perc: a beteg szervert nem ostromoljuk.
            // Friss idő kell: a sikertelen próba is sokáig tarthatott.
            message.NextAttemptAt = time.GetLocalNow().DateTime
                .AddMinutes(Math.Pow(2, message.Attempts));
            AppTelemetry.Mails.Add(1, new KeyValuePair<string, object?>("result", "failed"));
            activity?.SetStatus(ActivityStatusCode.Error, exception.Message);
            message.LastError = exception.Message[..Math.Min(500, exception.Message.Length)];
            logger.LogWarning(exception, "A(z) {Id}. levél {Attempts}. küldése nem sikerült",
                message.Id, message.Attempts);
        }

        // Leálláskor sem szakítjuk meg: a levél már elment, ezt le kell írni.
        await context.SaveChangesAsync(CancellationToken.None);
        return true;
    }
}
