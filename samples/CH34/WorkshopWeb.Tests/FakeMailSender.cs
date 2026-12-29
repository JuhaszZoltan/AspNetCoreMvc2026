using System.Collections.Concurrent;
using WorkshopWeb.Mail;

namespace WorkshopWeb.Tests;

// 20.: a levelek egy listába kerülnek, a teszt onnan olvassa ki őket.
public record SentMail(string Recipient, string Subject, string Body);

public class FakeMailSender : IMailSender
{
    public ConcurrentQueue<SentMail> Sent { get; } = [];
    public bool IsDown { get; set; }

    public async Task SendAsync(string recipient, string? replyTo, string subject, string body,
        CancellationToken cancellationToken)
    {
        await Task.Delay(20, cancellationToken);
        if (IsDown)
        {
            throw new IOException("A levelezőszerver nem válaszol.");
        }
        Sent.Enqueue(new SentMail(recipient, subject, body));
    }
}

// Óra, amelyet a teszt állít.
public class TestClock : TimeProvider
{
    public DateTime Now { get; set; } = DateTime.Now;

    public override DateTimeOffset GetUtcNow()
    {
        return new DateTimeOffset(Now).ToUniversalTime();
    }
}
