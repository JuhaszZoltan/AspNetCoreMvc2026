// Próba-fizetőszolgáltató, valódi pénz nélkül: dotnet run tools/test-pay.cs
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

using System.Collections.Concurrent;

const string apiKey = "proba-kulcs";
const string address = "http://localhost:5300";
ConcurrentDictionary<string, TestPayment> payments = new();
HttpClient http = new();

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(address);
WebApplication app = builder.Build();

// ----- Amit a bolt szervere hív -----

app.MapPost("/api/payments", (PaymentRequest request, HttpContext context) =>
{
    if (context.Request.Headers["X-Api-Key"] != apiKey)
    {
        return Results.Unauthorized();
    }
    // Ugyanaz a kulcs: ugyanaz a fizetés, nem egy második.
    TestPayment payment = payments.GetOrAdd(
        request.Key.ToString("N"), _ => new TestPayment(request));
    return Results.Ok(new
    {
        providerId = request.Key.ToString("N"),
        pageUrl = $"{address}/pay/{request.Key:N}"
    });
});

app.MapGet("/api/payments/{id}", (string id, HttpContext context) =>
    context.Request.Headers["X-Api-Key"] != apiKey ? Results.Unauthorized()
    : payments.TryGetValue(id, out TestPayment? payment)
        ? Results.Ok(new { state = payment.State, amount = payment.Request.Amount })
        : Results.NotFound());

// ----- Amit a vevő böngészője lát -----

app.MapGet("/pay/{id}", (string id) =>
{
    if (!payments.TryGetValue(id, out TestPayment? payment))
    {
        return Results.NotFound();
    }
    string html = $$"""
        <!DOCTYPE html>
        <html lang="hu">
        <head>
            <meta charset="utf-8">
            <title>Próbafizetés</title>
            <style>
                body { font: 18px sans-serif; max-width: 30rem; margin: 3rem auto; }
                button { font: inherit; display: block; width: 100%; margin: .5rem 0; padding: .6rem; }
            </style>
        </head>
        <body>
            <h1>Próbafizetés</h1>
            <p>{{payment.Request.OrderId}}. rendelés: <b>{{payment.Request.Amount}} Ft</b></p>
            <p>Állapot: {{payment.State}}</p>
            <form method="post">
                <button name="choice" value="pay">Fizetek</button>
                <button name="choice" value="close">Fizetek, és bezárom az ablakot</button>
                <button name="choice" value="fail">Nincs fedezet</button>
                <button name="choice" value="back">Vissza a boltba fizetés nélkül</button>
            </form>
        </body>
        </html>
        """;
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapPost("/pay/{id}", async (string id, HttpRequest request) =>
{
    if (!payments.TryGetValue(id, out TestPayment? payment))
    {
        return Results.NotFound();
    }
    string? choice = (await request.ReadFormAsync())["choice"];
    if (payment.State == "Pending" && choice is "pay" or "close" or "fail")
    {
        payment.State = choice == "fail" ? "Failed" : "Succeeded";
        await NotifyAsync(id, payment.Request.CallbackUrl);
    }
    return choice == "close"
        ? Results.Content("Fizetve. A boltnak a szerverünk szólt.", "text/plain; charset=utf-8")
        : Results.Redirect(payment.Request.ReturnUrl.ToString());
});

app.Run();

// Csak az azonosítót küldi: az eredményt a bolt kérdezze meg.
async Task NotifyAsync(string id, Uri callbackUrl)
{
    try
    {
        using FormUrlEncodedContent form = new([new("paymentId", id)]);
        using HttpResponseMessage response = await http.PostAsync(callbackUrl, form);
        Console.WriteLine($"Értesítés: {callbackUrl} → {(int)response.StatusCode}");
    }
    catch (HttpRequestException exception)
    {
        Console.WriteLine($"Az értesítés nem ért oda: {exception.Message}");
    }
}

record PaymentRequest(Guid Key, int OrderId, int Amount, Uri ReturnUrl, Uri CallbackUrl);

class TestPayment(PaymentRequest request)
{
    public PaymentRequest Request { get; } = request;
    public string State { get; set; } = "Pending";
}
