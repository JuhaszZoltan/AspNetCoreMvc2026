using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Mail;

// 20.2: a kimenő postaláda: a levél előbb adatbázissor, és csak utána küldés.
public class Outbox(ApplicationDbContext context, TimeProvider time)
{
    // Csak a contextbe teszi. A hívó mentésével együtt kerül az adatbázisba,
    // vagy ha az nem sikerül, azzal együtt vész el.
    public void Add(string recipient, string subject, string body,
        string? uniqueKey = null, string? replyTo = null)
    {
        DateTime now = time.GetLocalNow().DateTime;
        context.OutboxMessages.Add(new OutboxMessage
        {
            Recipient = recipient,
            ReplyTo = replyTo,
            Subject = subject,
            Body = body,
            UniqueKey = uniqueKey,
            CreatedAt = now,
            NextAttemptAt = now
        });
    }
}
