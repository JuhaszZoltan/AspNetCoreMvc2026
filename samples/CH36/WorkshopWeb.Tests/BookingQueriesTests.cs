using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.Queries;

namespace WorkshopWeb.Tests;

// 17.2 és 17.5: lapozás azonos időpontú sorokkal, havi összesítés.
public class BookingQueriesTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    [Fact]
    public async Task GetPage_FollowingNext_ReturnsEveryBookingOnce()
    {
        int[] ids = await AddBookingsAsync(count: 120);
        using ApplicationDbContext context = database.CreateContext();
        BookingQueries queries = new(context);

        List<int> seen = [];
        BookingRow? next = null;
        do
        {
            BookingPage page = await queries.GetPageAsync(next?.CreatedAt, next?.Id);
            seen.AddRange(page.Items.Select(row => row.Id));
            next = page.Next;
        } while (next is not null);

        Assert.Equal(ids.OrderDescending(), seen.Where(ids.Contains));
    }

    [Fact]
    public async Task GetIncome_SumsAndComparesMonths()
    {
        await AddBookingAsync(new DateTime(2031, 1, 10), price: 1000, seats: 2);
        await AddBookingAsync(new DateTime(2031, 1, 20), price: 3000, seats: 1);
        await AddBookingAsync(new DateTime(2031, 3, 5), price: 4000, seats: 1);
        await AddBookingAsync(new DateTime(2032, 1, 1), price: 9000, seats: 1);
        using ApplicationDbContext context = database.CreateContext();

        List<MonthlyIncome> income =
            await new BookingQueries(context).GetIncomeAsync(2031);

        Assert.Equal(
            [
                new MonthlyIncome(1, 2, 3, 5000, 5000, null),
                new MonthlyIncome(3, 1, 1, 4000, 9000, -1000)
            ], income);
    }

    // Mind ugyanabban a pillanatban: az azonosító dönti el a sorrendet.
    private async Task<int[]> AddBookingsAsync(int count)
    {
        int workshopId = await database.AddWorkshopAsync(capacity: count);
        DateTime now = DateTime.Now;
        using ApplicationDbContext context = database.CreateContext();
        List<Booking> bookings = Enumerable.Range(1, count)
            .Select(number => new Booking
            {
                WorkshopId = workshopId,
                User = new AppUser { FullName = $"Vendég {number}" },
                Seats = 1,
                CreatedAt = now
            }).ToList();
        context.Bookings.AddRange(bookings);
        await context.SaveChangesAsync();
        return bookings.Select(b => b.Id).ToArray();
    }

    private async Task AddBookingAsync(DateTime startsAt, int price, int seats)
    {
        using ApplicationDbContext context = database.CreateContext();
        context.Bookings.Add(new Booking
        {
            Workshop = new Workshop
            {
                Title = "Mérés", StartsAt = startsAt, Price = price,
                Capacity = 10, DurationHours = 1, CategoryId = 1
            },
            User = new AppUser { FullName = "Teszt Elek" },
            Seats = seats,
            CreatedAt = startsAt.AddDays(-7)
        });
        await context.SaveChangesAsync();
    }
}
