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
        IPage visitor = await RegisterAsync();

        await visitor.GotoAsync(url);
        await visitor.GetByLabel("Hány fő?").FillAsync("2");
        await visitor.GetByRole(AriaRole.Button, new() { Name = "Jelentkezem" }).ClickAsync();

        await Assertions.Expect(visitor.GetByText("Sikerült, várunk!")).ToBeVisibleAsync();
        // Vár, amíg teljesül: nem kell találgatni, mennyi idő alatt ér oda.
        await Assertions.Expect(watcher.Locator("#freeSeats")).ToHaveTextAsync("3");
    }

    // 33.6: üzenet két ablak között, közben egy elakadt küldés.
    [Fact]
    public async Task Chat_AppearsOnOtherPage_AndCanBeRetried()
    {
        IPage bela = await RegisterAsync();
        await ChooseNicknameAsync(bela, "Béla böngészője");
        await bela.GotoAsync("/forum/create?boardId=1");
        await bela.GetByLabel("A téma címe").FillAsync("Böngészős próba");
        await bela.GetByLabel("Hozzászólás").FillAsync("Szia!");
        await bela.GetByRole(AriaRole.Button, new() { Name = "Elküldöm" }).ClickAsync();
        await bela.GetByText("Böngészős próba").WaitForAsync();
        IPage anna = await RegisterAsync();
        await ChooseNicknameAsync(anna, "Anna böngészője");
        await anna.GotoAsync(bela.Url);
        await anna.GetByRole(AriaRole.Button, new() { Name = "Üzenet" }).ClickAsync();
        await anna.GetByRole(AriaRole.Heading, new() { Name = "Béla böngészője" }).WaitForAsync();

        await SendAsync(anna, "Itt vagy?");
        await Assertions.Expect(bela.Locator("#unreadCount")).ToHaveTextAsync("1");
        await bela.GotoAsync(anna.Url);
        await Assertions.Expect(anna.GetByText("Látta")).ToBeVisibleAsync();

        // Az első próbálkozás el sem indul.
        await anna.RouteAsync("**/api/messages/*", route => route.AbortAsync(),
            new() { Times = 1 });
        await SendAsync(anna, "Másodszorra megy el.");
        await anna.GetByRole(AriaRole.Button, new() { Name = "Újra" }).ClickAsync();
        await Assertions.Expect(bela.GetByText("Másodszorra megy el.")).ToHaveCountAsync(1);

        await SendAsync(bela, "Itt vagyok.");
        await Assertions.Expect(anna.Locator(".message").Last).ToContainTextAsync("Itt vagyok.");
    }

    private async Task<IPage> RegisterAsync()
    {
        IPage page = await browser.OpenAsync("/account/register");
        await page.GetByLabel("Név").FillAsync("Teszt Elek");
        await page.GetByLabel("E-mail-cím").FillAsync($"{Guid.NewGuid():N}@example.com");
        await page.GetByLabel("Jelszó", new() { Exact = true })
            .FillAsync(WorkshopWebFactory.Password);
        await page.GetByLabel("Jelszó még egyszer").FillAsync(WorkshopWebFactory.Password);
        await page.GetByRole(AriaRole.Button, new() { Name = "Regisztráció" }).ClickAsync();
        await page.GetByRole(AriaRole.Button, new() { Name = "Teszt Elek" }).WaitForAsync();
        return page;
    }

    private static async Task ChooseNicknameAsync(IPage page, string nickname)
    {
        await page.GotoAsync("/forum/nickname");
        await page.GetByLabel("Becenév").FillAsync(nickname);
        await page.GetByRole(AriaRole.Button, new() { Name = "Mentem" }).ClickAsync();
        await page.WaitForURLAsync("**/forum");
    }

    private static async Task SendAsync(IPage page, string text)
    {
        await page.GetByLabel("Üzenet", new() { Exact = true }).FillAsync(text);
        await page.Keyboard.PressAsync("Enter");
    }
}
