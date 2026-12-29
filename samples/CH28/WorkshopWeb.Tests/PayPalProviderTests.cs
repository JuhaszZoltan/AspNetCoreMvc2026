using System.Net;
using System.Text;
using WorkshopWeb.Models;
using WorkshopWeb.Payments;

namespace WorkshopWeb.Tests;

// 26.8: a PayPal-kliens próbája.
// A PayPal helyén egy kitalált válaszokat adó kezelő áll, hálózat nem kell hozzá.
public class PayPalProviderTests
{
    private readonly FakePayPal payPal = new();

    [Fact]
    public async Task Start_SendsWholeForintsAndKey_ReturnsPageUrl()
    {
        payPal.Answer = """
            { "id": "5O19", "status": "PAYER_ACTION_REQUIRED", "links": [
              { "rel": "self", "href": "https://api-m.sandbox.paypal.com/v2/checkout/orders/5O19" },
              { "rel": "payer-action", "href": "https://www.sandbox.paypal.com/checkoutnow?token=5O19" } ] }
            """;
        Guid key = Guid.NewGuid();

        StartedPayment started = await CreateProvider().StartAsync(new PaymentRequest(
            key, 12, 6490, new Uri("http://localhost/return"), new Uri("http://localhost/cb")));

        Assert.Equal("5O19", started.ProviderId);
        Assert.Equal("www.sandbox.paypal.com", started.PageUrl.Host);
        Assert.Contains("\"value\":\"6490\"", payPal.LastBody);
        Assert.Equal(key.ToString(), payPal.LastKey);
    }

    [Fact]
    public async Task GetResult_Approved_CapturesMoney()
    {
        payPal.Answer = """{ "id": "5O19", "status": "APPROVED" }""";
        payPal.CaptureAnswer = """
            { "id": "5O19", "status": "COMPLETED", "purchase_units": [ { "payments": {
              "captures": [ { "status": "COMPLETED",
                "amount": { "currency_code": "HUF", "value": "6490" } } ] } } ] }
            """;

        PaymentResult result =
            await CreateProvider().GetResultAsync("5O19", canCharge: true);

        Assert.Equal(new PaymentResult(PaymentState.Succeeded, 6490), result);
        Assert.Equal("/v2/checkout/orders/5O19/capture", payPal.LastPath);
        Assert.Equal("capture-5O19", payPal.LastKey);
    }

    [Theory]
    [InlineData("PAYER_ACTION_REQUIRED", true)]
    [InlineData("APPROVED", false)]
    public async Task GetResult_NotApprovedOrNotAllowed_DoesNotCapture(
        string status, bool canCharge)
    {
        payPal.Answer = $$"""{ "id": "5O19", "status": "{{status}}" }""";

        PaymentResult result = await CreateProvider().GetResultAsync("5O19", canCharge);

        Assert.Equal(PaymentState.Pending, result.State);
        Assert.Equal("/v2/checkout/orders/5O19", payPal.LastPath);
    }

    private PayPalProvider CreateProvider()
    {
        HttpClient http = new(payPal) { BaseAddress = new Uri("https://paypal.example/") };
        return new PayPalProvider(http, Microsoft.Extensions.Options.Options.Create(
            new PaymentOptions { ApiKey = "azonosito:titok" }));
    }

    private class FakePayPal : HttpMessageHandler
    {
        public string Answer { get; set; } = "{}";
        public string CaptureAnswer { get; set; } = "{}";
        public string LastPath { get; private set; } = "";
        public string LastBody { get; private set; } = "";
        public string? LastKey { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            string path = request.RequestUri!.AbsolutePath;
            string answer = path.EndsWith("/capture") ? CaptureAnswer : Answer;
            if (path == "/v1/oauth2/token")
            {
                answer = """{ "access_token": "proba", "expires_in": 32400 }""";
            }
            else
            {
                Assert.Equal("Bearer proba", request.Headers.Authorization?.ToString());
                LastPath = path;
                LastBody = request.Content is null ? ""
                    : await request.Content.ReadAsStringAsync(cancellationToken);
                LastKey = request.Headers.TryGetValues("PayPal-Request-Id", out var keys)
                    ? keys.Single() : null;
            }
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(answer, Encoding.UTF8, "application/json")
            };
        }
    }
}
