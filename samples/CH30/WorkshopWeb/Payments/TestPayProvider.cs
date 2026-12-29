using System.Net;
using WorkshopWeb.Models;

namespace WorkshopWeb.Payments;

// 26.2: a próbaszolgáltató.
// A tools/test-pay.cs próbaszolgáltatóhoz.
public class TestPayProvider(
    HttpClient http, ILogger<TestPayProvider> logger) : IPaymentProvider
{
    public async Task<StartedPayment> StartAsync(PaymentRequest request)
    {
        using HttpResponseMessage response =
            await http.PostAsJsonAsync("api/payments", request);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<StartedPayment>())!;
    }

    // Itt a jóváhagyás egyben terhelés is, ezért a canCharge nem számít.
    public async Task<PaymentResult> GetResultAsync(string providerId, bool canCharge)
    {
        using HttpResponseMessage response = await http.GetAsync(
            $"api/payments/{Uri.EscapeDataString(providerId)}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            // Válaszolt, és nem ismeri: ez eredmény, nem hálózati hiba.
            logger.LogWarning("Ismeretlen fizetés: {ProviderId}", providerId);
            return new PaymentResult(PaymentState.Failed, 0);
        }
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<PaymentResult>())!;
    }
}
