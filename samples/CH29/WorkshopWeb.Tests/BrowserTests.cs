using Microsoft.Playwright;

namespace WorkshopWeb.Tests;

// 23.5: valódi böngészővel, Playwrighttal.
// Valódi böngésző, valódi porton futó alkalmazás. Az összes többi teszt
// beállítása (tesztadatbázis, hamis levélküldő) itt is érvényes.
public sealed class BrowserFixture : IAsyncLifetime
{
    private IPlaywright playwright = null!;
    private IBrowser browser = null!;

    public WorkshopWebFactory Factory { get; } = new();

    public async Task InitializeAsync()
    {
        // A böngésző nem éri el a memóriában futó tesztszervert.
        Factory.UseKestrel(0);
        Factory.StartServer();
        playwright = await Playwright.CreateAsync();
        browser = await playwright.Chromium.LaunchAsync();
    }

    // Minden ablak külön látogató: a sütijeik nem keverednek.
    public async Task<IPage> OpenAsync(string url)
    {
        IBrowserContext context = await browser.NewContextAsync(new()
        {
            BaseURL = Factory.ClientOptions.BaseAddress.ToString(),
            Locale = "hu-HU"
        });
        IPage page = await context.NewPageAsync();
        await page.GotoAsync(url);
        return page;
    }

    public async Task DisposeAsync()
    {
        await browser.DisposeAsync();
        playwright.Dispose();
        await Factory.DisposeAsync();
    }
}

[Trait("Category", "Browser")]
public class BrowserTests(BrowserFixture browser) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task Booking_AppearsOnOtherOpenPage()
    {
        int workshopId = await browser.Factory.Database.AddWorkshopAsync(capacity: 5);
        string url = $"/workshops/details/{workshopId}";
        IPage watcher = await browser.OpenAsync(url);
        IPage visitor = await browser.OpenAsync("/account/register");
        await visitor.GetByLabel("Név").FillAsync("Teszt Elek");
        await visitor.GetByLabel("E-mail-cím").FillAsync($"{Guid.NewGuid():N}@example.com");
        await visitor.GetByLabel("Jelszó", new() { Exact = true })
            .FillAsync(WorkshopWebFactory.Password);
        await visitor.GetByLabel("Jelszó még egyszer").FillAsync(WorkshopWebFactory.Password);
        await visitor.GetByRole(AriaRole.Button, new() { Name = "Regisztráció" }).ClickAsync();

        await visitor.GotoAsync(url);
        await visitor.GetByLabel("Hány fő?").FillAsync("2");
        await visitor.GetByRole(AriaRole.Button, new() { Name = "Jelentkezem" }).ClickAsync();

        await Assertions.Expect(visitor.GetByText("Sikerült, várunk!")).ToBeVisibleAsync();
        // Vár, amíg teljesül: nem kell találgatni, mennyi idő alatt ér oda.
        await Assertions.Expect(watcher.Locator("#freeSeats")).ToHaveTextAsync("3");
    }
}
