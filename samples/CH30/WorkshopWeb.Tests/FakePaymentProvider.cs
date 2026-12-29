using System.Collections.Concurrent;
using WorkshopWeb.Models;
using WorkshopWeb.Payments;

namespace WorkshopWeb.Tests;

// 26.8: hamis fizetési szolgáltató.
// A fizetési szolgáltató helyén áll. A teszt dönti el, mi lesz a fizetéssel.
public class FakePaymentProvider : IPaymentProvider
{
    private readonly ConcurrentDictionary<string, PaymentResult> payments = new();
    private readonly ConcurrentDictionary<string, int> approved = new();

    public int Started => payments.Count;
    public int Questions { get; private set; }
    public bool IsOffline { get; set; }

    public Task<StartedPayment> StartAsync(PaymentRequest request)
    {
        string id = request.Key.ToString("N");
        payments.TryAdd(id, new PaymentResult(PaymentState.Pending, request.Amount));
        return Task.FromResult(new StartedPayment(
            id, new Uri($"http://fizetes.example/{id}")));
    }

    public Task<PaymentResult> GetResultAsync(string providerId, bool canCharge)
    {
        Questions++;
        if (IsOffline)
        {
            throw new HttpRequestException("A szolgáltató nem érhető el.");
        }
        if (canCharge && approved.TryRemove(providerId, out int amount))
        {
            Finish(providerId, PaymentState.Succeeded, amount);
        }
        // Más teszt fizetését nem ismeri, mint az igazi egy újraindítás után.
        return Task.FromResult(payments.GetValueOrDefault(
            providerId, new PaymentResult(PaymentState.Failed, 0)));
    }

    public void Finish(string providerId, PaymentState state, int amount = 1000)
    {
        payments[providerId] = new PaymentResult(state, amount);
    }

    // Mint a PayPalnál: a vevő jóváhagyta, de a pénz csak terheléskor mozdul.
    public void Approve(string providerId, int amount = 1000)
    {
        approved[providerId] = amount;
    }
}
