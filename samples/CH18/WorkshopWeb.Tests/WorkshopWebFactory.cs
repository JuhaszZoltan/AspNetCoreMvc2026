using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace WorkshopWeb.Tests;

// 11.3: az alkalmazás tesztváltozata: ugyanaz a Program.cs, más beállításokkal.
public class WorkshopWebFactory : WebApplicationFactory<Program>
{
    public const string StaffEmail = "munkatars@example.com";
    private const string Password = "teszt1234";

    public TestDatabase Database { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:DefaultConnection",
            TestDatabase.Connection);
        builder.UseSetting("Site:UploadFolder",
            Path.Combine(Path.GetTempPath(), "workshop-tests"));
        builder.UseSetting("Staff:Email", StaffEmail);
        builder.UseSetting("Staff:Password", Password);
    }

    // Az átirányítást nem követi, hogy a teszt lássa.
    public HttpClient CreateAnonymousClient()
    {
        return CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    public async Task<HttpClient> CreateVisitorClientAsync()
    {
        HttpClient client = CreateAnonymousClient();
        await PostFormAsync(client, "/account/register", "/account/register", new()
        {
            ["FullName"] = "Teszt Elek",
            ["Email"] = $"{Guid.NewGuid():N}@example.com",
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

    // Úgy küld űrlapot, mint a böngésző: letölti az oldalt,
    // és az ott talált tokent is visszaküldi.
    public static async Task<HttpResponseMessage> PostFormAsync(HttpClient client,
        string pageUrl, string postUrl, Dictionary<string, string> fields)
    {
        string html = await client.GetStringAsync(pageUrl);
        Match token = Regex.Match(html,
            @"name=""__RequestVerificationToken"" type=""hidden"" value=""([^""]+)""");
        fields["__RequestVerificationToken"] = token.Groups[1].Value;
        return await client.PostAsync(postUrl, new FormUrlEncodedContent(fields));
    }

    // A kifejezésből kiírt ékezetes betűk kódolva vannak: &#xE9;
    public static async Task<string> ReadTextAsync(HttpResponseMessage response)
    {
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }
}
