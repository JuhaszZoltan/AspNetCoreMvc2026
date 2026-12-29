using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WorkshopWeb.External;
using WorkshopWeb.Options;
using WorkshopWeb.Services;

namespace WorkshopWeb.Controllers.Api;

// 21.5: a fizetési szolgáltató értesítését fogadja.
// Nem böngésző hívja, süti nincs: az antiforgery helyett az aláírás véd.
[ApiController]
[Route("webhooks/payments")]
[IgnoreAntiforgeryToken]
public class PaymentWebhookController(
    BookingService bookingService, IOptions<ExternalOptions> options,
    TimeProvider time, ILogger<PaymentWebhookController> logger) : ControllerBase
{
    // POST: /webhooks/payments
    [HttpPost]
    [RequestSizeLimit(64 * 1024)]
    public async Task<IActionResult> Receive()
    {
        // Az aláírás a nyers szövegre szól, ezért nem modellkötéssel olvassuk.
        using StreamReader reader = new(Request.Body);
        string body = await reader.ReadToEndAsync();
        string? secret = options.Value.PaymentSecret;
        if (secret is null || !WebhookSignature.IsValid(secret,
            Request.Headers["X-Timestamp"], Request.Headers["X-Signature"],
            body, time.GetUtcNow()))
        {
            logger.LogWarning("Hibás aláírású fizetési értesítés");
            return Unauthorized();
        }

        PaymentEvent payment = JsonSerializer.Deserialize<PaymentEvent>(
            body, JsonSerializerOptions.Web)!;
        if (payment.Type == "payment.succeeded")
        {
            await bookingService.MarkPaidAsync(
                payment.BookingId, payment.Amount, payment.CreatedAt);
        }
        // Az ismeretlen típus is siker: hibára a szolgáltató újra elküldené.
        return Ok();
    }
}
