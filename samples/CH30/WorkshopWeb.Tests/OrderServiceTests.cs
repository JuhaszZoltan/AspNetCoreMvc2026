using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using WorkshopWeb.Data;
using WorkshopWeb.Mail;
using WorkshopWeb.Models;
using WorkshopWeb.Shop;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Tests;

// 25.6: másolt ár, elfogyó készlet, tizenkét egyidejű vevő.
public class OrderServiceTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    [Fact]
    public async Task Place_CopiesPriceAndDecreasesStock()
    {
        int productId = await database.AddProductAsync(stock: 5, price: 1000);
        string userId = await database.AddUserAsync();
        await database.AddToCartAsync(userId, productId, quantity: 2);

        int orderId = await PlaceAsync(userId, expectedTotal: 2000);

        await using ApplicationDbContext context = database.CreateContext();
        // Az utólag átírt ár a régi rendelést nem érinti.
        await context.Products.Where(p => p.Id == productId)
            .ExecuteUpdateAsync(set => set.SetProperty(p => p.Price, 9999));
        Order order = await context.Orders.Include(o => o.Items)
            .SingleAsync(o => o.Id == orderId);
        Assert.Equal(2000, order.Total);
        Assert.Equal(3, await GetStockAsync(productId));
        Assert.False(await context.CartItems.AnyAsync(i => i.UserId == userId));
    }

    [Fact]
    public async Task Place_OneProductMissing_ChangesNothing()
    {
        int plentiful = await database.AddProductAsync(stock: 5, price: 1000);
        int scarce = await database.AddProductAsync(stock: 1, price: 1000);
        string userId = await database.AddUserAsync();
        await database.AddToCartAsync(userId, plentiful, quantity: 1);
        await database.AddToCartAsync(userId, scarce, quantity: 2);

        await Assert.ThrowsAsync<OrderRejectedException>(
            () => PlaceAsync(userId, expectedTotal: 3000));

        Assert.Equal(5, await GetStockAsync(plentiful));
        await using ApplicationDbContext context = database.CreateContext();
        Assert.Equal(2, await context.CartItems.CountAsync(i => i.UserId == userId));
        Assert.False(await context.Orders.AnyAsync(o => o.UserId == userId));
    }

    [Fact]
    public async Task Place_PriceChangedMeanwhile_IsRejected()
    {
        int productId = await database.AddProductAsync(stock: 5, price: 1500);
        string userId = await database.AddUserAsync();
        await database.AddToCartAsync(userId, productId, quantity: 1);

        await Assert.ThrowsAsync<OrderRejectedException>(
            () => PlaceAsync(userId, expectedTotal: 1000));

        Assert.Equal(5, await GetStockAsync(productId));
    }

    [Fact]
    public async Task Place_TwelveBuyersAtOnce_NeverOversells()
    {
        int first = await database.AddProductAsync(stock: 5, price: 1000);
        int second = await database.AddProductAsync(stock: 5, price: 1000);
        List<string> userIds = [];
        for (int i = 0; i < 12; i++)
        {
            userIds.Add(await database.AddUserAsync());
            await database.AddToCartAsync(userIds[i], first, quantity: 1);
            await database.AddToCartAsync(userIds[i], second, quantity: 1);
        }

        int succeeded = await PlaceAtOnceAsync(userIds, expectedTotal: 2000);

        Assert.Equal(5, succeeded);
        Assert.Equal(0, await GetStockAsync(first));
        Assert.Equal(0, await GetStockAsync(second));
    }

    [Fact]
    public async Task Place_SameFormSentTwice_CreatesOneOrder()
    {
        int productId = await database.AddProductAsync(stock: 5, price: 1000);
        string userId = await database.AddUserAsync();
        await database.AddToCartAsync(userId, productId, quantity: 1);

        int succeeded = await PlaceAtOnceAsync([userId, userId], expectedTotal: 1000);

        Assert.Equal(1, succeeded);
        Assert.Equal(4, await GetStockAsync(productId));
    }

    private async Task<int> PlaceAtOnceAsync(List<string> userIds, int expectedTotal)
    {
        List<ApplicationDbContext> contexts = [];
        foreach (string _ in userIds)
        {
            ApplicationDbContext context = database.CreateRetryingContext();
            // Nyitott kapcsolattal várnak a rajtra, különben nem egyszerre indulnának.
            await context.Database.OpenConnectionAsync();
            contexts.Add(context);
        }

        bool[] results = await Task.WhenAll(contexts.Select(async (context, i) =>
        {
            try
            {
                await CreateService(context)
                    .PlaceAsync(userIds[i], CreateForm(expectedTotal));
                return true;
            }
            catch (OrderRejectedException)
            {
                return false;
            }
        }));

        contexts.ForEach(context => context.Dispose());
        return results.Count(succeeded => succeeded);
    }

    private async Task<int> PlaceAsync(string userId, int expectedTotal)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await CreateService(context)
            .PlaceAsync(userId, CreateForm(expectedTotal));
    }

    private async Task<int> GetStockAsync(int productId)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await context.Products.Where(p => p.Id == productId)
            .Select(p => p.Stock).SingleAsync();
    }

    private static CheckoutViewModel CreateForm(int expectedTotal)
    {
        return new CheckoutViewModel
        {
            Name = "Teszt Elek",
            Address = "3100 Salgótarján, Próba utca 1.",
            ExpectedTotal = expectedTotal
        };
    }

    private static OrderService CreateService(ApplicationDbContext context)
    {
        return new OrderService(context, new Outbox(context, TimeProvider.System),
            NullLogger<OrderService>.Instance);
    }
}
