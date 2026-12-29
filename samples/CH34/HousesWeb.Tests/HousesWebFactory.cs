using System.Text.RegularExpressions;
using HousesWeb.Data;
using HousesWeb.Models;
using HousesWeb.Tenancy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HousesWeb.Tests;

// 33.4: a tesztek alkalmazása.
// Két ház, mindkettőben ugyanaz a jelölés és ugyanaz a munkatárs.
public class HousesWebFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string Korong = "korong.example.com";
    public const string Bagoly = "bagoly.example.com";
    public const string Password = "teszt1234";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        SqlConnectionStringBuilder connection = new(
            Environment.GetEnvironmentVariable("TEST_DATABASE")
            ?? @"Server=(localdb)\MSSQLLocalDB;Trusted_Connection=True")
        {
            InitialCatalog = "HousesWebTests"
        };
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", connection.ConnectionString);
    }

    public async Task InitializeAsync()
    {
        await using (AsyncServiceScope scope = Services.CreateAsyncScope())
        {
            HousesDbContext context = scope.ServiceProvider.GetRequiredService<HousesDbContext>();
            await context.Database.EnsureDeletedAsync();
            await context.Database.MigrateAsync();
            context.AddRange(
                new Tenant { Name = "Korong", Host = Korong },
                new Tenant { Name = "Bagoly", Host = Bagoly });
            await context.SaveChangesAsync();
        }
        await Services.GetRequiredService<TenantRunner>().ForEachAsync(async services =>
        {
            HousesDbContext context = services.GetRequiredService<HousesDbContext>();
            StaffMember member = new() { Email = "anna@example.com" };
            member.PasswordHash = new PasswordHasher<StaffMember>()
                .HashPassword(member, Password);
            context.Add(member);
            context.Add(new Workshop
            {
                Code = "FAZEKAS-1",
                Title = $"Korongozás ({services.GetRequiredService<CurrentTenant>().Name})",
                StartsAt = DateTime.Now.AddDays(7)
            });
            await context.SaveChangesAsync();
        });
    }

    Task IAsyncLifetime.DisposeAsync()
    {
        return Task.CompletedTask;
    }

    public HttpClient CreateClientFor(string host)
    {
        return CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri($"https://{host}"),
            AllowAutoRedirect = false
        });
    }

    // Egy kérésnyi hatókör, a megadott ház nevében.
    public async Task<AsyncServiceScope> CreateScopeForAsync(string host)
    {
        AsyncServiceScope scope = Services.CreateAsyncScope();
        HousesDbContext context = scope.ServiceProvider.GetRequiredService<HousesDbContext>();
        scope.ServiceProvider.GetRequiredService<CurrentTenant>()
            .Set(await context.Tenants.SingleAsync(t => t.Host == host));
        return scope;
    }

    public static async Task<HttpResponseMessage> PostFormAsync(HttpClient client,
        string pageUrl, string postUrl, Dictionary<string, string> fields)
    {
        string html = await client.GetStringAsync(pageUrl);
        fields["__RequestVerificationToken"] = Regex.Match(html,
            @"name=""__RequestVerificationToken"" type=""hidden"" value=""([^""]+)""")
            .Groups[1].Value;
        return await client.PostAsync(postUrl, new FormUrlEncodedContent(fields));
    }
}
