using HousesWeb.Models;
using HousesWeb.Tenancy;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HousesWeb.Data;

// 33.3: két ház, két cím.
// Két próbaház, csak fejlesztéshez.
public static class HousesSeed
{
    public static async Task RunAsync(IServiceProvider services)
    {
        await using (AsyncServiceScope scope = services.CreateAsyncScope())
        {
            HousesDbContext context = scope.ServiceProvider.GetRequiredService<HousesDbContext>();
            await context.Database.MigrateAsync();
            if (await context.Tenants.AnyAsync())
            {
                return;
            }
            context.AddRange(
                new Tenant { Name = "Korong Kézművesház", Host = "korong.dev.localhost" },
                new Tenant { Name = "Bagoly Alkotóház", Host = "bagoly.dev.localhost" });
            await context.SaveChangesAsync();
        }
        await services.GetRequiredService<TenantRunner>().ForEachAsync(AddSamplesAsync);
    }

    private static async Task AddSamplesAsync(IServiceProvider services)
    {
        HousesDbContext context = services.GetRequiredService<HousesDbContext>();
        string house = services.GetRequiredService<CurrentTenant>().Name;
        StaffMember member = new() { Email = "anna@example.com" };
        member.PasswordHash = new PasswordHasher<StaffMember>()
            .HashPassword(member, "proba2027");
        context.Add(member);
        context.Add(new Workshop
        {
            Code = "FAZEKAS-1",
            Title = $"Korongozás ({house})",
            StartsAt = DateTime.Today.AddDays(7).AddHours(17)
        });
        await context.SaveChangesAsync();
    }
}
