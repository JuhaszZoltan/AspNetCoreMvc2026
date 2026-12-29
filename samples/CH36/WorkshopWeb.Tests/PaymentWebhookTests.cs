using System.Net;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using WorkshopWeb.Data;
using WorkshopWeb.External;
using WorkshopWeb.Mail;
using WorkshopWeb.Models;
using WorkshopWeb.Services;

namespace WorkshopWeb.Tests;

// 21.5: hamis, régi, átírt és kétszer megérkező értesítés.
public class PaymentWebhookTests(WorkshopWebFactory factory)
    : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Receive_SamePaymentTwice_CountsOnce()
    {
        int bookingId = await AddBookingAsync();

        Assert.Equal(HttpStatusCode.OK, await SendAsync(CreateBody(bookingId, 2000)));
        DateTime? first = await GetPaidAtAsync(bookingId);
        Assert.Equal(HttpStatusCode.OK, await SendAsync(
            CreateBody(bookingId, 2000, createdAt: "2026-12-26T08:00:00")));

        Assert.NotNull(first);
        Assert.Equal(first, await GetPaidAtAsync(bookingId));
    }

    [Theory]
    [InlineData("")]
    [InlineData("rovid")]
    public void Startup_WeakSecret_IsRefused(string secret)
    {
        using WebApplicationFactory<Program> weak = factory.WithWebHostBuilder(
            builder => builder.UseSetting("External:PaymentSecret", secret));

        Assert.Throws<OptionsValidationException>(() => weak.CreateClient());
    }

    [Fact]
    public async Task Cancel_AfterPayment_IsRefused()
    {
        int bookingId = await AddBookingAsync();
        await SendAsync(CreateBody(bookingId, 2000));
        await using ApplicationDbContext context = factory.Database.CreateContext();
        string userId = (await context.Bookings.FindAsync(bookingId))!.UserId;
        BookingService service = new(context, new Outbox(context, TimeProvider.System),
            TestEvents.NobodyListens, new FakeLiveUpdates(),
            NullLogger<BookingService>.Instance);

        Assert.False(await service.CancelAsync(bookingId, userId));
    }

    [Theory]
    [InlineData(0, "mas-titok")]
    [InlineData(-600, WorkshopWebFactory.PaymentSecret)]
    [InlineData(600, WorkshopWebFactory.PaymentSecret)]
    public async Task Receive_ForgedOrOld_IsRefused(int seconds, string secret)
    {
        int bookingId = await AddBookingAsync();

        HttpStatusCode status = await SendAsync(
            CreateBody(bookingId, 2000), seconds, secret);

        Assert.Equal(HttpStatusCode.Unauthorized, status);
        Assert.Null(await GetPaidAtAsync(bookingId));
    }

    [Fact]
    public async Task Receive_ChangedBody_IsRefused()
    {
        int bookingId = await AddBookingAsync();
        string signed = CreateBody(bookingId + 1, 2000);

        HttpStatusCode status = await SendAsync(
            signed, sentBody: CreateBody(bookingId, 2000));

        Assert.Equal(HttpStatusCode.Unauthorized, status);
    }

    [Fact]
    public async Task Receive_WrongAmount_IsNotPaid()
    {
        int bookingId = await AddBookingAsync();

        Assert.Equal(HttpStatusCode.OK, await SendAsync(CreateBody(bookingId, 1)));

        Assert.Null(await GetPaidAtAsync(bookingId));
    }

    private static string CreateBody(
        int bookingId, int amount, string createdAt = "2026-12-25T10:00:00")
    {
        return $$"""
            {"type":"payment.succeeded","bookingId":{{bookingId}},
            "amount":{{amount}},"createdAt":"{{createdAt}}"}
            """;
    }

    private async Task<HttpStatusCode> SendAsync(string body, int seconds = 0,
        string secret = WorkshopWebFactory.PaymentSecret, string? sentBody = null)
    {
        long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + seconds;
        using HttpRequestMessage request = new(HttpMethod.Post, "/webhooks/payments")
        {
            Content = new StringContent(
                sentBody ?? body, Encoding.UTF8, "application/json")
        };
        request.Headers.Add("X-Timestamp", timestamp.ToString());
        request.Headers.Add("X-Signature",
            WebhookSignature.Create(secret, timestamp, body));
        HttpResponseMessage response =
            await factory.CreateAnonymousClient().SendAsync(request);
        return response.StatusCode;
    }

    // Két hely, darabja 1000 Ft.
    private async Task<int> AddBookingAsync()
    {
        int workshopId = await factory.Database.AddWorkshopAsync(capacity: 5);
        string userId = await factory.Database.AddUserAsync();
        await using ApplicationDbContext context = factory.Database.CreateContext();
        Booking booking = new() { WorkshopId = workshopId, UserId = userId, Seats = 2 };
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();
        return booking.Id;
    }

    private async Task<DateTime?> GetPaidAtAsync(int bookingId)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        return await context.Bookings.Where(b => b.Id == bookingId)
            .Select(b => b.PaidAt).SingleAsync();
    }
}
