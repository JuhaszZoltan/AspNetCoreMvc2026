using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.Shop;

// A tesztosztályok egymás után fussanak: ugyanazt az adatbázist használják.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace WorkshopWeb.Tests;

// 11.2: külön adatbázis, amelyet a tesztek nyugodtan törölhetnek.
public class TestDatabase
{
    // A build-szerver környezeti változóban adja meg a sajátját.
    public static string Connection { get; } =
        Environment.GetEnvironmentVariable("TEST_DATABASE")
        ?? @"Server=(localdb)\MSSQLLocalDB;Database=WorkshopWebTests;"
        + "Trusted_Connection=True";

    // Tesztosztályonként egyszer: törlés, majd a migrációk.
    public TestDatabase()
    {
        using ApplicationDbContext context = CreateContext();
        context.Database.EnsureDeleted();
        context.Database.Migrate();
    }

    public ApplicationDbContext CreateContext()
    {
        DbContextOptions<ApplicationDbContext> options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(Connection)
            .Options;
        return new ApplicationDbContext(options);
    }

    // Mint élesben: az átmeneti hibánál újrakezdi. Saját tranzakciót nem enged.
    public ApplicationDbContext CreateRetryingContext()
    {
        DbContextOptions<ApplicationDbContext> options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(Connection, sql => sql.EnableRetryOnFailure(3,
                TimeSpan.FromSeconds(2), SqlErrors.Retryable))
            .Options;
        return new ApplicationDbContext(options);
    }

    public async Task<int> AddWorkshopAsync(int capacity, int daysFromNow = 7)
    {
        await using ApplicationDbContext context = CreateContext();
        Workshop workshop = new()
        {
            Title = $"Próba {Guid.NewGuid():N}",
            Description = "Tesztadat",
            StartsAt = DateTime.Today.AddDays(daysFromNow).AddHours(10),
            DurationHours = 2,
            Capacity = capacity,
            Price = 1000,
            IsForBeginners = true,
            CategoryId = 1
        };
        context.Workshops.Add(workshop);
        await context.SaveChangesAsync();
        return workshop.Id;
    }

    public async Task<string> AddUserAsync()
    {
        await using ApplicationDbContext context = CreateContext();
        AppUser user = new()
        {
            FullName = "Teszt Elek",
            Email = $"{Guid.NewGuid():N}@example.com"
        };
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user.Id;
    }

    public async Task<int> AddProductAsync(int stock, int price)
    {
        await using ApplicationDbContext context = CreateContext();
        Product product = new() { Description = "Tesztadat", Price = price, Stock = stock };
        context.Products.Add(product);
        await context.SaveChangesAsync();
        product.Name = $"Próbatermék {product.Id}";
        await context.SaveChangesAsync();
        return product.Id;
    }

    public async Task AddToCartAsync(string userId, int productId, int quantity)
    {
        await using ApplicationDbContext context = CreateContext();
        await new DatabaseCartStore(context, userId).SetAsync(productId, quantity);
    }

    // Egy darab ezerforintos termékről szól, a készlet utána négy.
    public async Task<Order> AddOrderAsync(string userId, DateTime? createdAt = null)
    {
        int productId = await AddProductAsync(stock: 4, price: 1000);
        await using ApplicationDbContext context = CreateContext();
        Order order = new()
        {
            UserId = userId,
            CreatedAt = createdAt ?? DateTime.Now,
            Name = "Teszt Elek",
            Address = "3100 Salgótarján, Próba utca 1.",
            Items =
            [
                new OrderItem
                {
                    ProductId = productId, ProductName = "Próbatermék",
                    UnitPrice = 1000, Quantity = 1
                }
            ]
        };
        context.Orders.Add(order);
        await context.SaveChangesAsync();
        return order;
    }
}
