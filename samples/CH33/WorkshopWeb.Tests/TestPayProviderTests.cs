using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using WorkshopWeb.Models;
using WorkshopWeb.Payments;

namespace WorkshopWeb.Tests;

// 26.8: mi eredmény, és mi az, amiből nem tudni semmit?
public class TestPayProviderTests
{
    // Újraindították, és elfelejtette a fizetést: ezt megmondta, tehát eredmény.
    [Fact]
    public async Task GetResult_UnknownPayment_IsFailed()
    {
        PaymentResult result = await CreateProvider(HttpStatusCode.NotFound)
            .GetResultAsync("elfelejtett", canCharge: true);

        Assert.Equal(PaymentState.Failed, result.State);
    }

    // Hibát adott: ebből nem derül ki, mi lett a pénzzel.
    [Fact]
    public async Task GetResult_ServerError_Throws()
    {
        await Assert.ThrowsAsync<HttpRequestException>(
            () => CreateProvider(HttpStatusCode.InternalServerError)
                .GetResultAsync("bármi", canCharge: true));
    }

    private static TestPayProvider CreateProvider(HttpStatusCode answer)
    {
        HttpClient http = new(new FixedAnswer(answer))
        {
            BaseAddress = new Uri("http://fizetes.example/")
        };
        return new TestPayProvider(http, NullLogger<TestPayProvider>.Instance);
    }

    private class FixedAnswer(HttpStatusCode status) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(status));
        }
    }
}
