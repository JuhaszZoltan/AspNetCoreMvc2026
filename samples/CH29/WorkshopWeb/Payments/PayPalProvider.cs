using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using WorkshopWeb.Models;

namespace WorkshopWeb.Payments;

// 26.6: ugyanaz a két művelet, igazi szolgáltatóval.
// PayPal Orders v2: létrehozás, átirányítás, terhelés (capture).
public class PayPalProvider(
    HttpClient http, IOptions<PaymentOptions> options) : IPaymentProvider
{
    public async Task<StartedPayment> StartAsync(PaymentRequest request)
    {
        using JsonDocument order = await SendAsync(
            HttpMethod.Post, "v2/checkout/orders", request.Key.ToString(), new
            {
                intent = "CAPTURE",
                purchase_units = new[]
                {
                    new
                    {
                        reference_id = request.OrderId.ToString(),
                        // A forintnak a PayPalnál nincs tizedesjegye.
                        amount = new
                        {
                            currency_code = "HUF",
                            value = request.Amount.ToString()
                        }
                    }
                },
                payment_source = new
                {
                    paypal = new
                    {
                        experience_context = new
                        {
                            return_url = request.ReturnUrl,
                            cancel_url = request.ReturnUrl,
                            user_action = "PAY_NOW"
                        }
                    }
                }
            });
        string pageUrl = order.RootElement.GetProperty("links").EnumerateArray()
            .Single(link => link.GetProperty("rel").GetString() == "payer-action")
            .GetProperty("href").GetString()!;
        return new StartedPayment(
            order.RootElement.GetProperty("id").GetString()!, new Uri(pageUrl));
    }

    public async Task<PaymentResult> GetResultAsync(string providerId, bool canCharge)
    {
        string url = $"v2/checkout/orders/{Uri.EscapeDataString(providerId)}";
        using JsonDocument order = await SendAsync(HttpMethod.Get, url);
        if (GetStatus(order) != "APPROVED" || !canCharge)
        {
            return ToResult(order);
        }
        // A vevő jóváhagyta, de a pénz csak ettől a hívástól mozdul.
        using JsonDocument captured = await SendAsync(
            HttpMethod.Post, $"{url}/capture", $"capture-{providerId}", new { });
        return ToResult(captured);
    }

    private static string GetStatus(JsonDocument order)
    {
        return order.RootElement.GetProperty("status").GetString()!;
    }

    private static PaymentResult ToResult(JsonDocument order)
    {
        if (GetStatus(order) != "COMPLETED")
        {
            return new PaymentResult(PaymentState.Pending, 0);
        }
        JsonElement capture = order.RootElement.GetProperty("purchase_units")[0]
            .GetProperty("payments").GetProperty("captures")[0];
        PaymentState state = capture.GetProperty("status").GetString() switch
        {
            "COMPLETED" => PaymentState.Succeeded,
            "DECLINED" or "FAILED" => PaymentState.Failed,
            _ => PaymentState.Pending
        };
        string value = capture.GetProperty("amount").GetProperty("value").GetString()!;
        return new PaymentResult(state,
            (int)decimal.Parse(value, CultureInfo.InvariantCulture));
    }

    private async Task<JsonDocument> SendAsync(
        HttpMethod method, string url, string? key = null, object? body = null)
    {
        using HttpRequestMessage request = new(method, url);
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", await GetTokenAsync());
        if (key is not null)
        {
            // Ugyanazzal a kulccsal ismételve nem lesz belőle második fizetés.
            request.Headers.Add("PayPal-Request-Id", key);
            request.Content = JsonContent.Create(body);
        }
        using HttpResponseMessage response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
    }

    private async Task<string> GetTokenAsync()
    {
        using HttpRequestMessage request = new(HttpMethod.Post, "v1/oauth2/token");
        // Az ApiKey itt „client id:secret” alakú.
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
            Convert.ToBase64String(Encoding.UTF8.GetBytes(options.Value.ApiKey ?? "")));
        request.Content = new FormUrlEncodedContent(
            [new("grant_type", "client_credentials")]);
        using HttpResponseMessage response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        using JsonDocument token =
            await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return token.RootElement.GetProperty("access_token").GetString()!;
    }
}
