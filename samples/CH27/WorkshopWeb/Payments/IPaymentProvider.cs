using WorkshopWeb.Models;

namespace WorkshopWeb.Payments;

// 26.2: a fizetési szolgáltató felülete.
// Amit egy fizetési szolgáltatótól kérünk. Mindegyik ezt a kettőt tudja.
public interface IPaymentProvider
{
    // Elindít egy fizetést. Ugyanazzal a kulccsal kétszer hívva ugyanazt adja.
    Task<StartedPayment> StartAsync(PaymentRequest request);

    // Megkérdezi a szolgáltatót, mi lett a fizetéssel. Ahol a jóváhagyás és a terhelés
    // két lépés, ott a canCharge engedi meg a másodikat.
    Task<PaymentResult> GetResultAsync(string providerId, bool canCharge);
}

public record PaymentRequest(
    Guid Key, int OrderId, int Amount, Uri ReturnUrl, Uri CallbackUrl);

// PageUrl: a szolgáltató fizetőoldala, ide kell küldeni a vevőt.
public record StartedPayment(string ProviderId, Uri PageUrl);

public record PaymentResult(PaymentState State, int Amount);
