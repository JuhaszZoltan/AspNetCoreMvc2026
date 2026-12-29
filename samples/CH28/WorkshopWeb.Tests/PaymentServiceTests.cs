using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using WorkshopWeb.Data;
using WorkshopWeb.Mail;
using WorkshopWeb.Models;
using WorkshopWeb.Options;
using WorkshopWeb.Payments;
using WorkshopWeb.Shop;

namespace WorkshopWeb.Tests;

// 26.8: a könyvelés szabályai: dupla értesítés, rossz összeg, elérhetetlen szolgáltató.
public class PaymentServiceTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    private readonly FakePaymentProvider provider = new();
    private readonly ErrorCounter log = new();

    [Fact]
    public async Task Check_Succeeded_MarksOrderPaidOnce()
    {
        (Order order, string providerId) = await StartAsync();
        provider.Finish(providerId, PaymentState.Succeeded);

        // Az értesítés, annak ismétlése és a visszatérő vevő egyszerre.
        await Task.WhenAll(Enumerable.Range(0, 4)
            .Select(_ => RunAsync(service => service.CheckAsync(providerId))));

        Assert.NotNull((await LoadAsync(order.Id)).PaidAt);
        Assert.Equal(0, log.Errors);
        await using ApplicationDbContext context = database.CreateContext();
        Assert.Equal(1, await context.OutboxMessages.CountAsync(
            m => m.Subject == $"Megjött a fizetés: {order.Id}. rendelés"));
    }

    [Fact]
    public async Task Check_StillPending_ChangesNothing()
    {
        (Order order, string providerId) = await StartAsync();

        await RunAsync(service => service.CheckAsync(providerId));

        Assert.True((await LoadAsync(order.Id)).IsOpen);
    }

    [Fact]
    public async Task Check_WrongAmount_DoesNotMarkPaid()
    {
        (Order order, string providerId) = await StartAsync();
        provider.Finish(providerId, PaymentState.Succeeded, amount: 1);

        await RunAsync(service => service.CheckAsync(providerId));

        Assert.Null((await LoadAsync(order.Id)).PaidAt);
        Assert.Equal(1, log.Errors);
    }

    [Fact]
    public async Task Check_UnknownId_DoesNotAskProvider()
    {
        await RunAsync(service => service.CheckAsync("kitalált"));

        Assert.Equal(0, provider.Questions);
    }

    [Fact]
    public async Task Start_TwiceAtOnce_OpensOnePayment()
    {
        string userId = await database.AddUserAsync();
        Order order = await database.AddOrderAsync(userId);

        string?[] urls = await Task.WhenAll(Enumerable.Range(0, 4)
            .Select(_ => RunAsync(service => service.StartAsync(order.Id, userId))));

        Assert.Single(urls.Distinct());
        Assert.Equal(1, provider.Started);
    }

    [Fact]
    public async Task Start_AfterFailure_OpensNewPayment()
    {
        (Order order, string providerId) = await StartAsync();
        provider.Finish(providerId, PaymentState.Failed);

        string? url = await RunAsync(
            service => service.StartAsync(order.Id, order.UserId));

        Assert.NotNull(url);
        Assert.DoesNotContain(providerId, url);
    }

    [Fact]
    public async Task Start_AlreadyPaidButUnnoticed_DoesNotChargeAgain()
    {
        (Order order, string providerId) = await StartAsync();
        provider.Finish(providerId, PaymentState.Succeeded);

        string? url = await RunAsync(
            service => service.StartAsync(order.Id, order.UserId));

        Assert.Null(url);
        Assert.NotNull((await LoadAsync(order.Id)).PaidAt);
    }

    // A nyitott fizetés kell hozzá: nélküle rossz okból lenne zöld.
    [Fact]
    public async Task Start_SomeoneElsesOrder_ReturnsNull()
    {
        (Order order, _) = await StartAsync();
        string strangerId = await database.AddUserAsync();

        Assert.Null(await RunAsync(service => service.StartAsync(order.Id, strangerId)));
    }

    [Fact]
    public async Task Start_CancelledOrder_ReturnsNull()
    {
        (Order order, _) = await StartAsync();
        await RunAsync(service => service.CancelOrderAsync(order.Id));

        Assert.Null(await RunAsync(service => service.StartAsync(order.Id, order.UserId)));
    }

    [Fact]
    public async Task CancelUnpaid_ReturnsStock_ButKeepsPaidOrder()
    {
        DateTime hourAgo = DateTime.Now.AddHours(-1);
        (Order forgotten, _) = await StartAsync(hourAgo);
        (Order paid, string providerId) = await StartAsync(hourAgo);
        provider.Finish(providerId, PaymentState.Succeeded);
        (Order recent, _) = await StartAsync();

        await RunAsync(service => service.CancelUnpaidAsync(DateTime.Now.AddMinutes(-30)));

        Assert.NotNull((await LoadAsync(forgotten.Id)).CancelledAt);
        Assert.NotNull((await LoadAsync(paid.Id)).PaidAt);
        Assert.True((await LoadAsync(recent.Id)).IsOpen);
        Assert.Equal(5, await GetStockAsync(forgotten));
        Assert.Equal(4, await GetStockAsync(paid));
    }

    // A 29. percben kezdett fizetni: a 30.-ban nem vesszük ki a kezéből.
    [Fact]
    public async Task CancelUnpaid_PaymentJustStarted_KeepsOrder()
    {
        (Order order, _) = await StartAsync(
            DateTime.Now.AddHours(-1), paymentAt: DateTime.Now.AddMinutes(-1));

        await RunAsync(service => service.CancelUnpaidAsync(DateTime.Now.AddMinutes(-30)));

        Assert.True((await LoadAsync(order.Id)).IsOpen);
    }

    // Jóváhagyta, de becsukta az ablakot: a munkás beszedi, nem mondja le.
    [Fact]
    public async Task CancelUnpaid_ApprovedPayment_ChargesIt()
    {
        (Order order, string providerId) = await StartAsync(DateTime.Now.AddHours(-1));
        provider.Approve(providerId);

        await RunAsync(service => service.CancelUnpaidAsync(DateTime.Now.AddMinutes(-30)));

        Assert.NotNull((await LoadAsync(order.Id)).PaidAt);
    }

    [Fact]
    public async Task Cancel_ApprovedPayment_IsNeverCharged()
    {
        (Order order, string providerId) = await StartAsync();
        provider.Approve(providerId);

        Assert.True(await RunAsync(service => service.CancelOrderAsync(order.Id)));
        // Egy nyitva maradt lapról utólag visszatér.
        PaymentState? state = await RunAsync(service => service.CheckAsync(providerId));

        Assert.Equal(PaymentState.Pending, state);
        Assert.Equal(0, log.Errors);
    }

    [Fact]
    public async Task CancelUnpaid_ProviderOffline_KeepsOrder()
    {
        (Order order, _) = await StartAsync(DateTime.Now.AddHours(-1));
        provider.IsOffline = true;

        await RunAsync(service => service.CancelUnpaidAsync(DateTime.Now.AddMinutes(-30)));

        Assert.True((await LoadAsync(order.Id)).IsOpen);
    }

    [Fact]
    public async Task Cancel_Twice_ReturnsStockOnce()
    {
        (Order order, _) = await StartAsync();

        Assert.True(await RunAsync(service => service.CancelOrderAsync(order.Id)));
        Assert.False(await RunAsync(service => service.CancelOrderAsync(order.Id)));

        Assert.Equal(5, await GetStockAsync(order));
    }

    private async Task<(Order, string)> StartAsync(
        DateTime? createdAt = null, DateTime? paymentAt = null)
    {
        string userId = await database.AddUserAsync();
        Order order = await database.AddOrderAsync(userId, createdAt);
        string? url = await RunAsync(service => service.StartAsync(order.Id, userId));
        await using ApplicationDbContext context = database.CreateContext();
        await context.Payments.Where(p => p.OrderId == order.Id)
            .ExecuteUpdateAsync(set => set.SetProperty(
                p => p.StartedAt, paymentAt ?? order.CreatedAt));
        return (order, url!.Split('/')[^1]);
    }

    private async Task<Order> LoadAsync(int id)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await context.Orders.SingleAsync(o => o.Id == id);
    }

    private async Task<int> GetStockAsync(Order order)
    {
        int productId = order.Items[0].ProductId;
        await using ApplicationDbContext context = database.CreateContext();
        return await context.Products.Where(p => p.Id == productId)
            .Select(p => p.Stock).SingleAsync();
    }

    // Minden hívás saját contextet kap, mint a weboldalon minden kérés.
    private async Task<T> RunAsync<T>(Func<PaymentService, Task<T>> action)
    {
        await using ApplicationDbContext context = database.CreateRetryingContext();
        Outbox outbox = new(context, TimeProvider.System);
        return await action(new PaymentService(context, provider,
            new OrderService(context, outbox, NullLogger<OrderService>.Instance), outbox,
            Microsoft.Extensions.Options.Options.Create(new SiteOptions()),
            log));
    }

    // A hibaként naplózott fizetést embernek kell megnéznie, ezért számít, hány van.
    private class ErrorCounter : ILogger<PaymentService>
    {
        private int errors;

        public int Errors => errors;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
            Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel >= LogLevel.Error)
            {
                Interlocked.Increment(ref errors);
            }
        }
    }
}
