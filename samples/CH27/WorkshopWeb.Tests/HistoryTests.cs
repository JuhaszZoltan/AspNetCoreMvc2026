using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.Repositories;
using WorkshopWeb.Services;

namespace WorkshopWeb.Tests;

// 17.3–17.4: visszavonható törlés és módosítási napló.
public class HistoryTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Delete_HidesWorkshop_RestoreBringsItBack()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        HttpClient client = await factory.CreateStaffClientAsync();
        string details = $"/workshops/details/{id}";

        await WorkshopWebFactory.PostFormAsync(client,
            $"/workshops/delete/{id}", $"/workshops/delete/{id}", []);
        HttpResponseMessage deleted = await client.GetAsync(details);
        await WorkshopWebFactory.PostFormAsync(client,
            "/admin/workshops/deleted", $"/admin/workshops/restore/{id}", []);
        HttpResponseMessage restored = await client.GetAsync(details);

        Assert.Equal(HttpStatusCode.NotFound, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, restored.StatusCode);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Remove_KeepsRow_WithBothSaveMethods(bool isAsync)
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        await using AsyncServiceScope scope = factory.Services.CreateAsyncScope();
        ApplicationDbContext context =
            scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Workshops.Remove(await context.Workshops.FirstAsync(w => w.Id == id));

        int _ = isAsync ? await context.SaveChangesAsync() : context.SaveChanges();

        Assert.True(await context.Workshops
            .IgnoreQueryFilters([QueryFilters.SoftDelete])
            .AnyAsync(w => w.Id == id && w.DeletedAt != null));
    }

    // Valaki épp jelentkezik: a törlés megvárja, és utána már látja.
    [Fact]
    public async Task Delete_DuringBooking_WaitsAndIsRefused()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        string userId = await factory.Database.AddUserAsync();
        using ApplicationDbContext booking = factory.Database.CreateContext();
        await using IDbContextTransaction transaction =
            await booking.Database.BeginTransactionAsync();
        await new WorkshopRepository(booking).LockAsync(id);
        await using AsyncServiceScope scope = factory.Services.CreateAsyncScope();
        WorkshopService service =
            scope.ServiceProvider.GetRequiredService<WorkshopService>();

        Task<bool> delete = service.DeleteAsync((await service.FindAsync(id))!);
        await Task.Delay(300);
        Assert.False(delete.IsCompleted);
        booking.Bookings.Add(new Booking
        {
            WorkshopId = id, UserId = userId, Seats = 1, CreatedAt = DateTime.Now
        });
        await booking.SaveChangesAsync();
        await transaction.CommitAsync();

        Assert.False(await delete);
    }

    // A törölt foglalkozás sora is hivatkozik a kategóriára.
    [Fact]
    public async Task DeleteCategory_WithDeletedWorkshop_AsksForTarget()
    {
        using ApplicationDbContext context = factory.Database.CreateContext();
        Category category = new() { Name = "Bőr" };
        context.Workshops.Add(new Workshop
        {
            Title = "Törölt", DeletedAt = DateTime.Now, Category = category
        });
        await context.SaveChangesAsync();
        HttpClient client = await factory.CreateStaffClientAsync();
        string url = $"/admin/categories/delete/{category.Id}";

        HttpResponseMessage response =
            await WorkshopWebFactory.PostFormAsync(client, url, url, []);

        Assert.Equal(url, response.Headers.Location?.OriginalString);
        Assert.Contains("Válaszd ki, hová kerüljenek",
            await WorkshopWebFactory.ReadTextAsync(await client.GetAsync(url)));
    }

    [Fact]
    public async Task Edit_LogsOnlyChangedProperties()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        HttpClient client = await factory.CreateStaffClientAsync();
        using ApplicationDbContext context = factory.Database.CreateContext();
        Workshop before = await context.Workshops.AsNoTracking().FirstAsync(w => w.Id == id);

        await WorkshopWebFactory.PostFormAsync(client,
            $"/workshops/edit/{id}", $"/workshops/edit/{id}", new()
            {
                ["Title"] = before.Title,
                ["Description"] = before.Description,
                ["CategoryId"] = "1",
                ["StartsAt"] = $"{before.StartsAt:yyyy-MM-ddTHH:mm}",
                ["DurationHours"] = "2",
                ["Capacity"] = "5",
                ["Price"] = "1500",
                ["IsForBeginners"] = "true",
                ["Version"] = Convert.ToBase64String(before.Version)
            });

        AuditEntry entry = Assert.Single(await context.AuditEntries
            .Where(a => a.EntityName == nameof(Workshop) && a.EntityId == id)
            .ToListAsync());
        Assert.Equal(nameof(Workshop.Price), entry.PropertyName);
        Assert.Equal("1000", entry.OldValue);
        Assert.Equal("1500", entry.NewValue);
        Assert.NotNull(entry.UserId);
    }
}
