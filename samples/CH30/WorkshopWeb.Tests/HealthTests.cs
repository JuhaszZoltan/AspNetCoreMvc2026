using System.Net;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 24.1: a beragadt levél jelez, de az oldal kiszolgál.
public class HealthTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Ready_StuckMail_IsDegradedButStillServes()
    {
        HttpClient client = factory.CreateAnonymousClient();
        Assert.Equal("Healthy", await client.GetStringAsync("/health/ready"));

        await using ApplicationDbContext context = factory.Database.CreateContext();
        context.OutboxMessages.Add(new OutboxMessage
        {
            Recipient = "vendeg@example.com",
            Subject = "Elakadt levél",
            CreatedAt = DateTime.Now.AddMinutes(-20)
        });
        await context.SaveChangesAsync();

        HttpResponseMessage response = await client.GetAsync("/health/ready");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Degraded", await response.Content.ReadAsStringAsync());

        // Azóta elment egy másik: a szerver jó, csak az a levél rossz.
        context.OutboxMessages.Add(new OutboxMessage
        {
            Recipient = "vendeg@example.com",
            Subject = "Elküldött levél",
            CreatedAt = DateTime.Now,
            SentAt = DateTime.Now
        });
        await context.SaveChangesAsync();
        Assert.Equal("Healthy", await client.GetStringAsync("/health/ready"));
    }
}
