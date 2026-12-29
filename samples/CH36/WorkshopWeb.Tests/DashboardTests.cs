using System.Net;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.Queries;

namespace WorkshopWeb.Tests;

// 30.4: az üres hónap is megjelenik.
public class DashboardTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    // Egy olyan év, amelyben más teszt nem dolgozik.
    private static readonly DateOnly first = new(2012, 11, 1);

    [Fact]
    public async Task Income_CoversEveryMonthAndBothSources()
    {
        await AddBookingAsync(new DateTime(2012, 11, 30, 23, 0, 0), seats: 2, price: 5000);
        await AddBookingAsync(new DateTime(2013, 2, 1), seats: 1, price: 9000);
        await AddOrderAsync(paidAt: new DateTime(2013, 1, 1), quantity: 3, price: 1000);
        await AddOrderAsync(paidAt: null, quantity: 1, price: 7777);

        await using ApplicationDbContext context = factory.Database.CreateContext();
        List<IncomeMonth> income = await new DashboardQueries(context).GetIncomeAsync(first, 3);

        // Decemberben nem volt semmi, a február már kívül esik.
        Assert.Equal(
            [
                new IncomeMonth(new DateOnly(2012, 11, 1), 10000, 0),
                new IncomeMonth(new DateOnly(2012, 12, 1), 0, 0),
                new IncomeMonth(new DateOnly(2013, 1, 1), 0, 3000)
            ], income);
    }

    [Theory]
    [InlineData("", 6)]
    [InlineData("?months=12", 12)]
    [InlineData("?months=1000000", 6)]
    [InlineData("?months=abc", 6)]
    public async Task Page_ShowsOnlyOfferedPeriods(string query, int expected)
    {
        HttpClient staff = await factory.CreateStaffClientAsync();

        string html = await WorkshopWebFactory.ReadTextAsync(await staff.GetAsync("/admin" + query));

        Assert.Contains($"Bevétel az elmúlt {expected} hónapban", html);
    }

    [Fact]
    public async Task Page_IsForStaffOnly()
    {
        HttpClient visitor = await factory.CreateVisitorClientAsync();

        HttpResponseMessage response = await visitor.GetAsync("/admin");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private async Task AddBookingAsync(DateTime startsAt, int seats, int price)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        context.Bookings.Add(new Booking
        {
            User = CreateUser(), Seats = seats, CreatedAt = startsAt.AddDays(-7),
            Workshop = new Workshop
            {
                Title = "Régi alkalom", StartsAt = startsAt, DurationHours = 2,
                Capacity = 10, Price = price, CategoryId = 1
            }
        });
        await context.SaveChangesAsync();
    }

    private async Task AddOrderAsync(DateTime? paidAt, int quantity, int price)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        context.Orders.Add(new Order
        {
            User = CreateUser(), CreatedAt = new DateTime(2012, 12, 31),
            Name = "Teszt Elek", Address = "Próba utca 1.", PaidAt = paidAt,
            Items =
            [
                new OrderItem
                {
                    Quantity = quantity, UnitPrice = price,
                    Product = new Product { Name = "Régi termék", Price = price, Stock = 1 }
                }
            ]
        });
        await context.SaveChangesAsync();
    }

    private static AppUser CreateUser()
    {
        string email = $"{Guid.NewGuid():N}@example.com";
        return new AppUser { UserName = email, Email = email, FullName = "Teszt Elek" };
    }
}
