using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using WorkshopWeb.Archive;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 28.7: ami az archívumba ment, az hiánytalanul visszajön.
public class ArchiveTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    private static readonly DateTime longAgo = DateTime.Now.AddYears(-2);
    private static readonly DateTime yearAgo = DateTime.Now.AddYears(-1);

    [Fact]
    public async Task Product_ArchivedAndRestored_IsTheSame()
    {
        int id = await database.AddProductAsync(stock: 7, price: 1234);
        await SetDeletedAtAsync(id, longAgo);

        await RunAsync(archive => archive.ArchiveProductsAsync(yearAgo));
        bool isGone = await FindProductAsync(id) is null;
        await RestoreAsync(nameof(Product), id);

        Product? restored = await FindProductAsync(id);
        Assert.True(isGone);
        Assert.Equal((id, $"Próbatermék {id}", 1234, 7, null), (restored!.Id,
            restored.Name, restored.Price, restored.Stock, restored.DeletedAt));
    }

    [Fact]
    public async Task ArchiveProducts_SkipsRecentAndOrdered()
    {
        int recent = await database.AddProductAsync(stock: 1, price: 1000);
        await SetDeletedAtAsync(recent, DateTime.Now);
        int ordered = (await AddClosedOrderAsync(DateTime.Now)).Items[0].ProductId;
        await SetDeletedAtAsync(ordered, longAgo);

        await RunAsync(archive => archive.ArchiveProductsAsync(yearAgo));

        Assert.NotNull(await FindProductAsync(recent));
        Assert.NotNull(await FindProductAsync(ordered));
    }

    // Az elsőnek már van sora az archívumban, ezért az egyedi index visszautasítja.
    [Fact]
    public async Task ArchiveProducts_OneFails_OthersStillMove()
    {
        int failing = await database.AddProductAsync(stock: 1, price: 1000);
        int healthy = await database.AddProductAsync(stock: 1, price: 1000);
        await SetDeletedAtAsync(failing, longAgo);
        await SetDeletedAtAsync(healthy, longAgo);
        await using ApplicationDbContext context = database.CreateContext();
        context.ArchiveEntries.Add(new ArchiveEntry
        {
            EntityName = nameof(Product), EntityId = failing, Title = "Régi", Data = "{}",
            ArchivedAt = longAgo
        });
        await context.SaveChangesAsync();

        await RunAsync(archive => archive.ArchiveProductsAsync(yearAgo));

        Assert.NotNull(await FindProductAsync(failing));
        Assert.Null(await FindProductAsync(healthy));
    }

    [Fact]
    public async Task Order_ArchivedAndRestored_KeepsItemsAndPayments()
    {
        Order order = await AddClosedOrderAsync(longAgo);

        await RunAsync(archive => archive.ArchiveOrdersAsync(yearAgo));
        bool isGone = await FindOrderAsync(order.Id) is null;
        await RestoreAsync(nameof(Order), order.Id);

        Order? restored = await FindOrderAsync(order.Id);
        Assert.True(isGone);
        Assert.Equal("Próbatermék", restored!.Items.Single().ProductName);
        Assert.Equal(PaymentState.Succeeded, restored.Payments.Single().State);
        Assert.NotNull(restored.PaidAt);
    }

    [Fact]
    public async Task ArchiveOrders_SkipsOpen()
    {
        Order open = await database.AddOrderAsync(await database.AddUserAsync(), longAgo);

        await RunAsync(archive => archive.ArchiveOrdersAsync(yearAgo));

        Assert.NotNull(await FindOrderAsync(open.Id));
    }

    [Fact]
    public async Task RestoreOrder_ProductStillArchived_SaysWhichOneFirst()
    {
        Order order = await AddClosedOrderAsync(longAgo);
        int productId = order.Items[0].ProductId;
        await RunAsync(archive => archive.ArchiveOrdersAsync(yearAgo));
        await SetDeletedAtAsync(productId, longAgo);
        await RunAsync(archive => archive.ArchiveProductsAsync(yearAgo));

        RestoreRejectedException exception =
            await Assert.ThrowsAsync<RestoreRejectedException>(
                () => RestoreAsync(nameof(Order), order.Id));
        await RestoreAsync(nameof(Product), productId);
        await RestoreAsync(nameof(Order), order.Id);

        Assert.Contains("Próbatermék", exception.Message);
        Assert.NotNull(await FindOrderAsync(order.Id));
    }

    [Fact]
    public async Task Restore_TwiceAtOnce_RestoresOnce()
    {
        int id = await database.AddProductAsync(stock: 7, price: 1234);
        await SetDeletedAtAsync(id, longAgo);
        await RunAsync(archive => archive.ArchiveProductsAsync(yearAgo));
        int entryId = await FindEntryAsync(nameof(Product), id);

        bool[] results = await Task.WhenAll(Enumerable.Range(0, 4)
            .Select(async _ =>
            {
                try
                {
                    await RunAsync(archive => archive.RestoreAsync(entryId));
                    return true;
                }
                catch (RestoreRejectedException)
                {
                    return false;
                }
            }));

        Assert.Single(results, isRestored => isRestored);
    }

    private async Task<Order> AddClosedOrderAsync(DateTime createdAt)
    {
        Order order = await database.AddOrderAsync(await database.AddUserAsync(), createdAt);
        await using ApplicationDbContext context = database.CreateContext();
        context.Payments.Add(new Payment
        {
            OrderId = order.Id, Amount = 1000, State = PaymentState.Succeeded,
            StartedAt = createdAt, ProviderId = Guid.NewGuid().ToString()
        });
        await context.SaveChangesAsync();
        await context.Orders.Where(o => o.Id == order.Id).ExecuteUpdateAsync(
            set => set.SetProperty(o => o.PaidAt, createdAt));
        return order;
    }

    private async Task SetDeletedAtAsync(int productId, DateTime deletedAt)
    {
        await using ApplicationDbContext context = database.CreateContext();
        await context.Products.Where(p => p.Id == productId).ExecuteUpdateAsync(
            set => set.SetProperty(p => p.DeletedAt, deletedAt));
    }

    private async Task<Product?> FindProductAsync(int id)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await context.Products.IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    private async Task<Order?> FindOrderAsync(int id)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await context.Orders.Include(o => o.Items).Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    private async Task<int> FindEntryAsync(string entityName, int entityId)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await context.ArchiveEntries
            .Where(e => e.EntityName == entityName && e.EntityId == entityId)
            .Select(e => e.Id)
            .SingleAsync();
    }

    private async Task RestoreAsync(string entityName, int entityId)
    {
        int id = await FindEntryAsync(entityName, entityId);
        await RunAsync(archive => archive.RestoreAsync(id));
    }

    private async Task<T> RunAsync<T>(Func<ArchiveService, Task<T>> action)
    {
        await using ApplicationDbContext context = database.CreateRetryingContext();
        return await action(new ArchiveService(
            context, NullLogger<ArchiveService>.Instance));
    }
}
