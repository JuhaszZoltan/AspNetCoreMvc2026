using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using WorkshopWeb.Archive;
using WorkshopWeb.External;
using WorkshopWeb.Mail;
using WorkshopWeb.Payments;

namespace WorkshopWeb.Tests;

// 11.3: az alkalmazás tesztváltozata: ugyanaz a Program.cs, más beállításokkal.
public class WorkshopWebFactory : WebApplicationFactory<Program>
{
    public const string StaffEmail = "munkatars@example.com";
    public const string Password = "teszt1234";
    public const string PaymentSecret = "teszt-titok-0123456789";

    public TestDatabase Database { get; } = new();
    public FakeMailSender Mail { get; } = new();
    public FakeRateServer Rates { get; } = new();
    public FakePaymentProvider Payments { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:DefaultConnection",
            TestDatabase.Connection);
        builder.UseSetting("Site:UploadFolder",
            Path.Combine(Path.GetTempPath(), "workshop-tests"));
        builder.UseSetting("Site:LoginsPerMinute", "1000");
        builder.UseSetting("Site:MessagesPerMinute", "5");
        builder.UseSetting("Staff:Email", StaffEmail);
        builder.UseSetting("Staff:Password", Password);
        builder.UseSetting("Mail:Host", "teszt");
        builder.UseSetting("External:PaymentSecret", PaymentSecret);
        builder.ConfigureTestServices(services =>
        {
            // A háttérmunka ne fusson a tesztek alatt: azok maguk léptetik.
            services.Remove(services.Single(
                s => s.ImplementationType == typeof(OutboxWorker)));
            services.Remove(services.Single(
                s => s.ImplementationType == typeof(ReminderWorker)));
            services.Remove(services.Single(
                s => s.ImplementationType == typeof(UnpaidOrderWorker)));
            services.Remove(services.Single(
                s => s.ImplementationType == typeof(ArchiveWorker)));
            services.AddSingleton<IPaymentProvider>(Payments);
            services.AddSingleton<IMailSender>(Mail);
            services.AddHttpClient<ExchangeRateClient>()
                .ConfigurePrimaryHttpMessageHandler(() => Rates);
        });
    }

    // Az átirányítást nem követi, hogy a teszt lássa.
    public HttpClient CreateAnonymousClient()
    {
        return CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    public async Task<HttpClient> CreateVisitorClientAsync(string? email = null)
    {
        HttpClient client = CreateAnonymousClient();
        await PostFormAsync(client, "/account/register", "/account/register", new()
        {
            ["FullName"] = "Teszt Elek",
            ["Email"] = email ?? $"{Guid.NewGuid():N}@example.com",
            ["Password"] = Password,
            ["PasswordAgain"] = Password
        });
        return client;
    }

    public async Task<HttpClient> CreateStaffClientAsync()
    {
        HttpClient client = CreateAnonymousClient();
        await PostFormAsync(client, "/account/login", "/account/login", new()
        {
            ["Email"] = StaffEmail,
            ["Password"] = Password
        });
        return client;
    }

    // A SignalR kliense nem ezt a HttpClientet használja, neki a süti kell.
    public async Task<string> GetCookieAsync(string email)
    {
        HttpResponseMessage response = await PostFormAsync(
            CreateAnonymousClient(), "/account/login", "/account/login", new()
            {
                ["Email"] = email,
                ["Password"] = Password
            });
        return string.Join("; ", response.Headers.GetValues("Set-Cookie")
            .Select(cookie => cookie.Split(';')[0]));
    }

    public HubConnection CreateHubConnection(string url, string? cookie = null)
    {
        return new HubConnectionBuilder()
            .WithUrl(new Uri(Server.BaseAddress, url), options =>
            {
                // A tesztszervernek nincs portja: a kérések memóriában mennek.
                options.HttpMessageHandlerFactory = _ => Server.CreateHandler();
                options.Transports = HttpTransportType.LongPolling;
                if (cookie is not null)
                {
                    options.Headers["Cookie"] = cookie;
                }
            })
            .Build();
    }

    // Úgy küld űrlapot, mint a böngésző: letölti az oldalt,
    // és az ott talált tokent is visszaküldi.
    public static async Task<HttpResponseMessage> PostFormAsync(HttpClient client,
        string pageUrl, string postUrl, Dictionary<string, string> fields)
    {
        string html = await client.GetStringAsync(pageUrl);
        fields["__RequestVerificationToken"] = FindToken(html);
        return await client.PostAsync(postUrl, new FormUrlEncodedContent(fields));
    }

    public static string FindToken(string html)
    {
        return Regex.Match(html,
            @"name=""__RequestVerificationToken"" type=""hidden"" value=""([^""]+)""")
            .Groups[1].Value;
    }

    // A kifejezésből kiírt ékezetes betűk kódolva vannak: &#xE9;
    public static async Task<string> ReadTextAsync(HttpResponseMessage response)
    {
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }
}
