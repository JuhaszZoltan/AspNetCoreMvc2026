using System.Net;
using System.Text;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 30.3: az előnézet nem változtat semmin, az átvétel egyszer fut le.
public class ImportTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    private const string CreateUrl = "/admin/imports/create";

    [Fact]
    public async Task Preview_ChangesNothing_ApplyDoes()
    {
        int supplierId = await AddSupplierAsync(("A-1", 100), ("A-2", 200));
        HttpClient staff = await factory.CreateStaffClientAsync();

        string id = await UploadAsync(staff, supplierId, "a-1;A-1;db;150\nA-2;A-2;db;200\nA-3;A-3;db;300\n");
        Assert.Equal([("A-1", 100), ("A-2", 200)], await LoadPricesAsync(supplierId));
        string preview = await WorkshopWebFactory.ReadTextAsync(
            await staff.GetAsync($"/admin/imports/details/{id}"));
        Assert.Contains("1 új", preview);
        Assert.Contains("1 változik", preview);
        Assert.Contains("1 ugyanaz", preview);

        await ApplyAsync(staff, id);
        Assert.Equal([("A-1", 150), ("A-2", 200), ("A-3", 300)],
            await LoadPricesAsync(supplierId));
    }

    [Fact]
    public async Task WrongRow_BlocksTheWholeFile()
    {
        int supplierId = await AddSupplierAsync(("A-1", 100));
        HttpClient staff = await factory.CreateStaffClientAsync();

        string id = await UploadAsync(staff, supplierId, "A-1;A-1;db;150\nA-2;A-2;db;ingyen\n");
        string html = await ApplyAsync(staff, id);

        Assert.Contains("Nem jó ár: „ingyen”", html);
        Assert.Contains("Hibás sorral nem vehető át.", html);
        Assert.Equal([("A-1", 100)], await LoadPricesAsync(supplierId));
    }

    [Fact]
    public async Task ChangedSincePreview_IsShownAgain()
    {
        int supplierId = await AddSupplierAsync(("A-1", 100));
        HttpClient staff = await factory.CreateStaffClientAsync();
        string first = await UploadAsync(staff, supplierId, "A-1;A-1;db;150\n");
        string second = await UploadAsync(staff, supplierId, "A-1;A-1;db;170\n");
        await ApplyAsync(staff, second);

        Assert.Contains("Közben változott az árlista.", await ApplyAsync(staff, first));
        Assert.Equal([("A-1", 170)], await LoadPricesAsync(supplierId));

        // Az új előnézet már a 170-hez hasonlít, ez átvehető.
        Assert.Contains("Az új árlista él.", await ApplyAsync(staff, first));
        Assert.Equal([("A-1", 150)], await LoadPricesAsync(supplierId));
    }

    [Fact]
    public async Task Apply_TwiceAtOnce_AddsRowsOnce()
    {
        int supplierId = await AddSupplierAsync();
        HttpClient staff = await factory.CreateStaffClientAsync();
        string id = await UploadAsync(staff, supplierId, "A-1;A-1;db;150\n");

        string[] pages = await Task.WhenAll(ApplyAsync(staff, id), ApplyAsync(staff, id));

        Assert.All(pages, page => Assert.Contains("Átvéve:", page));
        Assert.Equal([("A-1", 150)], await LoadPricesAsync(supplierId));
    }

    [Fact]
    public async Task DamagedFile_ShowsMessage()
    {
        int supplierId = await AddSupplierAsync();
        HttpClient staff = await factory.CreateStaffClientAsync();

        HttpResponseMessage response = await PostFileAsync(
            staff, supplierId, [1, 2, 3, 4], "arak.xlsx");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Ez a fájl sérült, vagy nem táblázat.",
            await WorkshopWebFactory.ReadTextAsync(response));
    }

    // ----- Segédmetódusok -----

    private static async Task<string> UploadAsync(HttpClient client, int supplierId, string rows)
    {
        byte[] content = Encoding.UTF8.GetBytes("Cikkszám;Megnevezés;Egység;Nettó ár\n" + rows);
        HttpResponseMessage response = await PostFileAsync(client, supplierId, content, "arak.csv");
        return response.Headers.Location!.ToString().Split('/')[^1];
    }

    private static async Task<HttpResponseMessage> PostFileAsync(
        HttpClient client, int supplierId, byte[] content, string fileName)
    {
        string token = WorkshopWebFactory.FindToken(await client.GetStringAsync(CreateUrl));
        using MultipartFormDataContent form = new()
        {
            { new StringContent(token), "__RequestVerificationToken" },
            { new StringContent($"{supplierId}"), "SupplierId" },
            { new ByteArrayContent(content), "File", fileName }
        };
        return await client.PostAsync(CreateUrl, form);
    }

    // Az átirányítás utáni oldalt adja vissza, rajta az üzenettel.
    private static async Task<string> ApplyAsync(HttpClient client, string id)
    {
        await WorkshopWebFactory.PostFormAsync(client, CreateUrl, $"/admin/imports/apply/{id}", []);
        return await WorkshopWebFactory.ReadTextAsync(
            await client.GetAsync($"/admin/imports/details/{id}"));
    }

    private async Task<int> AddSupplierAsync(params (string Code, int Price)[] materials)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        Supplier supplier = new()
        {
            Name = $"Próba {Guid.NewGuid():N}",
            Materials = materials.Select(m => new Material
            {
                Code = m.Code, Name = m.Code, Unit = "db", Price = m.Price
            }).ToList()
        };
        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync();
        return supplier.Id;
    }

    private async Task<List<(string Code, int Price)>> LoadPricesAsync(int supplierId)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        List<Material> materials = await context.Materials
            .Where(m => m.SupplierId == supplierId).OrderBy(m => m.Code).ToListAsync();
        return materials.Select(m => (m.Code, m.Price)).ToList();
    }
}
