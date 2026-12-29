using System.Net;
using Microsoft.Extensions.DependencyInjection;
using WorkshopWeb.External;

namespace WorkshopWeb.Tests;

// 21.3: húsz egyszerre érkező kérés, egyetlen hívás; hibás válasz.
public class ExchangeRatesTests
{
    private readonly FakeRateServer server = new();
    private readonly ExchangeRates rates;

    public ExchangeRatesTests()
    {
        ServiceCollection services = new();
        services.AddLogging();
        services.AddHybridCache();
        services.AddTransient<ExchangeRates>();
        services.AddHttpClient<ExchangeRateClient>(
                client => client.BaseAddress = new Uri("https://teszt.example/v2/"))
            .ConfigurePrimaryHttpMessageHandler(() => server);
        rates = services.BuildServiceProvider().GetRequiredService<ExchangeRates>();
    }

    [Fact]
    public async Task GetEuro_TwentyAtOnce_AsksServerOnce()
    {
        ExchangeRate?[] results = await Task.WhenAll(
            Enumerable.Range(0, 20).Select(_ => rates.GetEuroAsync()));

        Assert.All(results, rate => Assert.Equal(250m, rate?.Rate));
        Assert.Equal(1, server.Requests);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError, "")]
    [InlineData(HttpStatusCode.OK, "<html>Karbantartás</html>")]
    [InlineData(HttpStatusCode.OK, """{"rate":0}""")]
    public async Task GetEuro_BadAnswer_ReturnsNullAndRemembersIt(
        HttpStatusCode status, string body)
    {
        server.Status = status;
        server.Body = body;

        Assert.Null(await rates.GetEuroAsync());
        Assert.Null(await rates.GetEuroAsync());

        Assert.Equal(1, server.Requests);
    }
}
