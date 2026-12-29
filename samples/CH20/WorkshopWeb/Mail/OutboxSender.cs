using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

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
        DateTime now = time.GetLocalNow().DateTime;
        await using IDbContextTransaction transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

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

        try
        {
            await mailSender.SendAsync(message.Recipient, message.Subject,
                message.Body ?? "", cancellationToken);
            message.SentAt = now;
            message.Body = null;
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            message.Attempts++;
            // 2, 4, 8, 16 … perc: a beteg szervert nem ostromoljuk.
            // Friss idő kell: a sikertelen próba is sokáig tarthatott.
            message.NextAttemptAt = time.GetLocalNow().DateTime
                .AddMinutes(Math.Pow(2, message.Attempts));
            message.LastError = exception.Message[..Math.Min(500, exception.Message.Length)];
            logger.LogWarning(exception, "A(z) {Id}. levél {Attempts}. küldése nem sikerült",
                message.Id, message.Attempts);
        }

        // Leálláskor sem szakítjuk meg: a levél már elment, ezt le kell írni.
        await context.SaveChangesAsync(CancellationToken.None);
        await transaction.CommitAsync(CancellationToken.None);
        return true;
    }
}
