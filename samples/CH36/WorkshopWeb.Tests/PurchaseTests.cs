using System.Net;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 29.1: tételek létrehozása, módosítása, idegen tétel azonosítója.
public class PurchaseTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    private const string CreateUrl = "/admin/purchases/create";

    [Fact]
    public async Task Create_SavesRowsWithOwnPrices()
    {
        (int supplierId, int[] materialIds) = await AddSupplierAsync(1000, 250);
        Dictionary<string, string> form = CreateForm(supplierId,
            (0, materialIds[0], 2), (0, materialIds[1], 4));
        form["Items[0].UnitPrice"] = "1";

        Purchase purchase = await CreateAsync(form);

        Assert.Equal(3000, purchase.Total);
    }

    [Fact]
    public async Task Edit_RemovesChangesAndAddsRows()
    {
        (int supplierId, int[] materialIds) = await AddSupplierAsync(1000, 250, 90, 40);
        Purchase purchase = await CreateAsync(CreateForm(supplierId,
            (0, materialIds[0], 2), (0, materialIds[1], 4)));
        PurchaseItem kept = purchase.Items.Single(i => i.MaterialId == materialIds[1]);

        // Az első sor hiányzik, a második átírva, két új jött.
        Dictionary<string, string> form = CreateForm(supplierId,
            (kept.Id, materialIds[1], 5), (0, materialIds[2], 1), (0, materialIds[3], 1));
        await EditAsync(purchase, form);

        Purchase changed = await LoadAsync(purchase.Id);
        Assert.Equal([(materialIds[1], 5), (materialIds[2], 1), (materialIds[3], 1)],
            changed.Items.OrderBy(i => i.Id).Select(i => (i.MaterialId, i.Quantity)));
        Assert.Equal(kept.Id, changed.Items.Min(i => i.Id));
    }

    [Fact]
    public async Task Edit_RowOfAnotherPurchase_IsNotTouched()
    {
        (int supplierId, int[] materialIds) = await AddSupplierAsync(1000);
        Purchase other = await CreateAsync(CreateForm(supplierId, (0, materialIds[0], 3)));
        Purchase own = await CreateAsync(CreateForm(supplierId, (0, materialIds[0], 1)));

        await EditAsync(own, CreateForm(supplierId, (other.Items[0].Id, materialIds[0], 99)));

        Assert.Equal(3, (await LoadAsync(other.Id)).Items.Single().Quantity);
        Assert.Equal(99, (await LoadAsync(own.Id)).Items.Single().Quantity);
    }

    [Fact]
    public async Task Edit_OnlyARowChangedMeanwhile_IsConflict()
    {
        (int supplierId, int[] materialIds) = await AddSupplierAsync(1000);
        Purchase opened = await CreateAsync(CreateForm(supplierId, (0, materialIds[0], 1)));
        int rowId = opened.Items[0].Id;
        await EditAsync(opened, CreateForm(supplierId, (rowId, materialIds[0], 2)));

        HttpResponseMessage response = await EditAsync(opened,
            CreateForm(supplierId, (rowId, materialIds[0], 3)));

        Assert.Contains("Közben valaki más is módosította",
            await WorkshopWebFactory.ReadTextAsync(response));
        Assert.Equal(2, (await LoadAsync(opened.Id)).Items.Single().Quantity);
    }

    [Fact]
    public async Task Create_WrongRows_ShowsErrorInTheRow()
    {
        (int supplierId, int[] materialIds) = await AddSupplierAsync(1000);
        (_, int[] foreignIds) = await AddSupplierAsync(1000);
        HttpClient staff = await factory.CreateStaffClientAsync();

        string html = await WorkshopWebFactory.ReadTextAsync(
            await WorkshopWebFactory.PostFormAsync(staff, CreateUrl, CreateUrl,
                CreateForm(supplierId, (0, materialIds[0], 0), (0, materialIds[0], 1),
                    (0, foreignIds[0], 1))));

        Assert.Contains("A mennyiség 1 és 1000 között lehet.", html);
        Assert.Contains("Ez az anyag már szerepel feljebb.", html);
        Assert.Contains("Ezt nem ez a beszállító árulja.", html);
    }

    [Fact]
    public async Task Create_WithoutRows_IsRejected()
    {
        (int supplierId, _) = await AddSupplierAsync(1000);
        HttpClient staff = await factory.CreateStaffClientAsync();

        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            staff, CreateUrl, CreateUrl, CreateForm(supplierId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Legalább egy tétel kell.",
            await WorkshopWebFactory.ReadTextAsync(response));
    }

    // ----- Segédmetódusok -----

    // Az üres sor nulla azonosítóval megy, ahogy a sablonból.
    private static Dictionary<string, string> CreateForm(int supplierId,
        params (int Id, int MaterialId, int Quantity)[] rows)
    {
        Dictionary<string, string> form = new()
        {
            ["SupplierId"] = $"{supplierId}",
            ["NeededBy"] = "2030-01-15"
        };
        for (int i = 0; i < rows.Length; i++)
        {
            form[$"Items[{i}].Id"] = $"{rows[i].Id}";
            form[$"Items[{i}].MaterialId"] = $"{rows[i].MaterialId}";
            form[$"Items[{i}].Quantity"] = $"{rows[i].Quantity}";
        }
        return form;
    }

    private async Task<Purchase> CreateAsync(Dictionary<string, string> form)
    {
        HttpClient staff = await factory.CreateStaffClientAsync();
        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            staff, CreateUrl, CreateUrl, form);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        return await LoadAsync(int.Parse(response.Headers.Location!.ToString().Split('/')[^1]));
    }

    // Azzal a verzióval küldi el, amelyet a kapott rendelés betöltésekor látott.
    private async Task<HttpResponseMessage> EditAsync(
        Purchase opened, Dictionary<string, string> form)
    {
        HttpClient staff = await factory.CreateStaffClientAsync();
        form["Version"] = Convert.ToBase64String(opened.Version);
        return await WorkshopWebFactory.PostFormAsync(
            staff, CreateUrl, $"/admin/purchases/edit/{opened.Id}", form);
    }

    private async Task<Purchase> LoadAsync(int id)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        return await context.Purchases.Include(p => p.Items).SingleAsync(p => p.Id == id);
    }

    private async Task<(int SupplierId, int[] MaterialIds)> AddSupplierAsync(params int[] prices)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        Supplier supplier = new()
        {
            Name = $"Próba {Guid.NewGuid():N}",
            Materials = prices.Select((price, i) => new Material
            {
                Code = $"A{i}", Name = $"Anyag {i}", Unit = "db", Price = price
            }).ToList()
        };
        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync();
        return (supplier.Id, supplier.Materials.Select(m => m.Id).ToArray());
    }
}
