using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 30.1–30.2: saját beküldés, keret fölötti összeg, közben megváltozott rendelés.
public class ApprovalTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Submitted_ApprovedByColleague_KeepsHistoryAndSendsMail()
    {
        HttpClient anna = await CreateStaffAsync();
        HttpClient bela = await CreateStaffAsync(limit: 5000);
        Purchase purchase = await AddPurchaseAsync(price: 5000);

        await StepAsync(anna, purchase.Id, PurchaseAction.Submit);
        await StepAsync(bela, purchase.Id, PurchaseAction.Approve);

        Purchase approved = await LoadAsync(purchase.Id);
        Assert.Equal(PurchaseStatus.Approved, approved.Status);
        Assert.Equal([PurchaseAction.Submit, PurchaseAction.Approve],
            approved.Events.OrderBy(e => e.Id).Select(e => e.Action));
        await using ApplicationDbContext context = factory.Database.CreateContext();
        Assert.Equal(1, await context.OutboxMessages.CountAsync(
            m => m.Subject == $"Anyagrendelés: {purchase.Id}"));
    }

    [Fact]
    public async Task Approve_OwnSubmission_IsForbidden()
    {
        HttpClient bela = await CreateStaffAsync(limit: 5000);
        Purchase purchase = await AddPurchaseAsync(price: 1000);
        await StepAsync(bela, purchase.Id, PurchaseAction.Submit);

        HttpResponseMessage response = await StepAsync(bela, purchase.Id, PurchaseAction.Approve);

        Assert.StartsWith("/account/denied", response.Headers.Location!.PathAndQuery);
        Assert.Equal(PurchaseStatus.Submitted, (await LoadAsync(purchase.Id)).Status);
    }

    [Theory]
    [InlineData(4999)]
    [InlineData(null)]
    public async Task Approve_AboveLimit_IsForbidden(int? limit)
    {
        HttpClient anna = await CreateStaffAsync();
        HttpClient bela = await CreateStaffAsync(limit);
        Purchase purchase = await AddPurchaseAsync(price: 5000);
        await StepAsync(anna, purchase.Id, PurchaseAction.Submit);

        await StepAsync(bela, purchase.Id, PurchaseAction.Approve);

        Assert.Equal(PurchaseStatus.Submitted, (await LoadAsync(purchase.Id)).Status);
    }

    [Fact]
    public async Task Reject_NeedsReason()
    {
        HttpClient anna = await CreateStaffAsync();
        HttpClient bela = await CreateStaffAsync(limit: 5000);
        Purchase purchase = await AddPurchaseAsync(price: 1000);
        await StepAsync(anna, purchase.Id, PurchaseAction.Submit);

        await StepAsync(bela, purchase.Id, PurchaseAction.Reject, " ");
        Assert.Equal(PurchaseStatus.Submitted, (await LoadAsync(purchase.Id)).Status);

        await StepAsync(bela, purchase.Id, PurchaseAction.Reject, "Van még raktáron.");
        Assert.Equal(PurchaseStatus.Rejected, (await LoadAsync(purchase.Id)).Status);
    }

    [Fact]
    public async Task Approve_ChangedSinceOpened_IsRefused()
    {
        HttpClient anna = await CreateStaffAsync();
        HttpClient bela = await CreateStaffAsync(limit: 5000);
        Purchase purchase = await AddPurchaseAsync(price: 1000);
        await StepAsync(anna, purchase.Id, PurchaseAction.Submit);
        byte[] seen = (await LoadAsync(purchase.Id)).Version;

        // Visszavonja, közben átírhatná, és újra beküldi.
        await StepAsync(anna, purchase.Id, PurchaseAction.Withdraw);
        await StepAsync(anna, purchase.Id, PurchaseAction.Submit);
        await StepAsync(bela, purchase.Id, PurchaseAction.Approve, version: seen);

        Assert.Equal(PurchaseStatus.Submitted, (await LoadAsync(purchase.Id)).Status);
    }

    [Fact]
    public async Task Edit_AfterSubmit_IsRefused()
    {
        HttpClient anna = await CreateStaffAsync();
        Purchase purchase = await AddPurchaseAsync(price: 1000);
        await StepAsync(anna, purchase.Id, PurchaseAction.Submit);
        Purchase submitted = await LoadAsync(purchase.Id);

        HttpResponseMessage page = await anna.GetAsync($"/admin/purchases/edit/{purchase.Id}");
        await WorkshopWebFactory.PostFormAsync(anna, "/admin/purchases/create",
            $"/admin/purchases/edit/{purchase.Id}", new()
            {
                ["SupplierId"] = $"{submitted.SupplierId}",
                ["NeededBy"] = "2030-01-15",
                ["Version"] = Convert.ToBase64String(submitted.Version),
                ["Items[0].Id"] = $"{submitted.Items[0].Id}",
                ["Items[0].MaterialId"] = $"{submitted.Items[0].MaterialId}",
                ["Items[0].Quantity"] = "1000"
            });

        Assert.Equal(HttpStatusCode.Redirect, page.StatusCode);
        Assert.Equal(1, (await LoadAsync(purchase.Id)).Items.Single().Quantity);
    }

    [Fact]
    public async Task Bulk_OneProblem_DoesNotStopTheRest()
    {
        HttpClient anna = await CreateStaffAsync();
        HttpClient bela = await CreateStaffAsync(limit: 5000);
        List<Purchase> purchases = [];
        // A második túl drága, a harmadik közben megváltozik.
        foreach (int price in new[] { 1000, 9000, 1000, 1000 })
        {
            Purchase purchase = await AddPurchaseAsync(price);
            await StepAsync(anna, purchase.Id, PurchaseAction.Submit);
            purchases.Add(await LoadAsync(purchase.Id));
        }
        await StepAsync(anna, purchases[2].Id, PurchaseAction.Withdraw);
        await StepAsync(anna, purchases[2].Id, PurchaseAction.Submit);

        await ApproveAsync(bela, purchases);

        List<PurchaseStatus> statuses = [];
        foreach (Purchase purchase in purchases)
        {
            statuses.Add((await LoadAsync(purchase.Id)).Status);
        }
        Assert.Equal([PurchaseStatus.Approved, PurchaseStatus.Submitted,
            PurchaseStatus.Submitted, PurchaseStatus.Approved], statuses);
        string html = await WorkshopWebFactory.ReadTextAsync(
            await bela.GetAsync("/admin/approvals"));
        Assert.Contains("Jóváhagyva: 2 rendelés.", html);
        Assert.Contains($"{purchases[1].Id}. (nem hagyhatod jóvá), "
            + $"{purchases[2].Id}. (közben megváltozott)", html);
    }

    // ----- Segédmetódusok -----

    private static async Task ApproveAsync(HttpClient client, List<Purchase> purchases)
    {
        // Ugyanaz a név többször: ehhez a szótár nem jó.
        string html = await client.GetStringAsync("/admin/approvals");
        List<KeyValuePair<string, string>> fields =
        [
            new("__RequestVerificationToken", WorkshopWebFactory.FindToken(html)),
            .. purchases.Select(p => KeyValuePair.Create("selected", $"{p.Id}")),
            .. purchases.Select(p => KeyValuePair.Create(
                $"versions[{p.Id}]", Convert.ToBase64String(p.Version)))
        ];
        await client.PostAsync("/admin/approvals/approve", new FormUrlEncodedContent(fields));
    }

    // Ha nem kap verziót, a mostanit küldi, mint aki épp megnyitotta az oldalt.
    private async Task<HttpResponseMessage> StepAsync(HttpClient client, int id,
        PurchaseAction action, string? reason = null, byte[]? version = null)
    {
        version ??= (await LoadAsync(id)).Version;
        return await WorkshopWebFactory.PostFormAsync(client,
            "/admin/purchases/create", $"/admin/purchases/step/{id}", new()
            {
                ["Kind"] = $"{action}",
                ["Version"] = Convert.ToBase64String(version),
                ["Reason"] = reason ?? ""
            });
    }

    private async Task<HttpClient> CreateStaffAsync(int? limit = null)
    {
        string email = $"{Guid.NewGuid():N}@example.com";
        await using AsyncServiceScope scope = factory.Services.CreateAsyncScope();
        UserManager<AppUser> userManager =
            scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        AppUser user = new()
        {
            UserName = email, Email = email, FullName = "Próba Munkatárs", ApprovalLimit = limit
        };
        await userManager.CreateAsync(user, WorkshopWebFactory.Password);
        await userManager.AddToRoleAsync(user, RoleNames.Staff);

        HttpClient client = factory.CreateAnonymousClient();
        await WorkshopWebFactory.PostFormAsync(client, "/account/login", "/account/login", new()
        {
            ["Email"] = email,
            ["Password"] = WorkshopWebFactory.Password
        });
        return client;
    }

    // Egy darab egy anyagból, így a végösszeg az ár.
    private async Task<Purchase> AddPurchaseAsync(int price)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        Supplier supplier = new() { Name = $"Próba {Guid.NewGuid():N}" };
        Purchase purchase = new()
        {
            Supplier = supplier,
            CreatedById = await context.Users
                .Where(u => u.Email == WorkshopWebFactory.StaffEmail)
                .Select(u => u.Id).SingleAsync(),
            NeededBy = new DateOnly(2030, 1, 15),
            Items =
            [
                new PurchaseItem
                {
                    Material = new Material
                    {
                        Supplier = supplier, Code = "A", Name = "Anyag", Unit = "db", Price = price
                    },
                    Quantity = 1, UnitPrice = price
                }
            ]
        };
        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();
        return purchase;
    }

    private async Task<Purchase> LoadAsync(int id)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        return await context.Purchases
            .Include(p => p.Items)
            .Include(p => p.Events)
            .SingleAsync(p => p.Id == id);
    }
}
