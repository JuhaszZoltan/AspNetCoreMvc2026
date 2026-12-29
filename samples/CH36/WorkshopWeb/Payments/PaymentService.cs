using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WorkshopWeb.Data;
using WorkshopWeb.Mail;
using WorkshopWeb.Models;
using WorkshopWeb.Options;
using WorkshopWeb.Shop;

namespace WorkshopWeb.Payments;

// 26.3–26.5: a fizetés indítása, könyvelése, lemondása.
public class PaymentService(
    ApplicationDbContext context,
    IPaymentProvider provider,
    OrderService orderService,
    Outbox outbox,
    IOptions<SiteOptions> site,
    ILogger<PaymentService> logger)
{
    // A fizetőoldal címe, vagy null, ha ezt a rendelést nem lehet kifizetni.
    public async Task<string?> StartAsync(int orderId, string userId)
    {
        Order? order = await orderService.FindAsync(orderId, userId);
        if (order is null || !order.IsOpen)
        {
            return null;
        }
        Payment? payment = await FindOpenAsync(orderId);
        if (payment?.ProviderId is not null)
        {
            // Lehet, hogy már fizetett, csak mi nem tudunk róla.
            await CheckAsync(payment.ProviderId);
            payment = await FindOpenAsync(orderId);
        }
        payment ??= await CreateAsync(orderId, userId);
        if (payment is null || payment.PageUrl is not null)
        {
            return payment?.PageUrl;
        }

        StartedPayment started = await provider.StartAsync(new PaymentRequest(
            payment.Key, orderId, payment.Amount,
            new Uri($"{site.Value.BaseUrl}/payments/return/{payment.Id}"),
            new Uri($"{site.Value.BaseUrl}/payments/callback")));
        await context.Payments
            .Where(p => p.Id == payment.Id)
            .ExecuteUpdateAsync(set => set
                .SetProperty(p => p.ProviderId, started.ProviderId)
                .SetProperty(p => p.PageUrl, started.PageUrl.ToString()));
        return started.PageUrl.ToString();
    }

    // A vevő visszatérésekor. null, ha nincs ilyen fizetése.
    public async Task<Payment?> FindAsync(int id, string userId)
    {
        return await context.Payments
            .AsNoTracking()
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Id == id && p.Order.UserId == userId);
    }

    // Megkérdezi a szolgáltatót, és könyvel. Bárki, bármikor, akárhányszor hívhatja.
    public async Task<PaymentState?> CheckAsync(string providerId, bool canCharge = true)
    {
        Payment? payment = await context.Payments
            .AsNoTracking()
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.ProviderId == providerId);
        if (payment is null || payment.State != PaymentState.Pending)
        {
            return payment?.State;
        }
        // Lemondott rendelésre már nem kérünk pénzt.
        canCharge = canCharge && payment.Order.CancelledAt is null;
        PaymentResult result = await provider.GetResultAsync(providerId, canCharge);
        if (result.State != PaymentState.Pending)
        {
            await context.InTransactionAsync(() => TryBookAsync(payment, result));
        }
        return result.State;
    }

    // Lemondás előtt is rákérdez: hátha közben megjött a pénz.
    // De ha még nem mozdult, akkor aki lemond, attól már nem kérjük.
    public async Task<bool> CancelOrderAsync(int orderId, bool canCharge = false)
    {
        Payment? payment = await FindOpenAsync(orderId);
        if (payment?.ProviderId is not null)
        {
            await CheckAsync(payment.ProviderId, canCharge);
        }
        return await orderService.CancelAsync(orderId);
    }

    // Aki azóta se nem rendelt, se nem próbált fizetni, annak a készletét
    // visszaadjuk a többieknek.
    public async Task<int> CancelUnpaidAsync(DateTime idleSince)
    {
        List<int> ids = await context.Orders
            .Where(o => o.PaidAt == null && o.CancelledAt == null
                && o.CreatedAt < idleSince
                && !context.Payments.Any(p => p.OrderId == o.Id
                    && p.StartedAt >= idleSince))
            .Select(o => o.Id)
            .ToListAsync();
        int count = 0;
        foreach (int id in ids)
        {
            try
            {
                // Aki jóváhagyta a fizetést, csak nem tért vissza, az venni akart.
                count += await CancelOrderAsync(id, canCharge: true) ? 1 : 0;
            }
            catch (Exception exception) when (IsOffline(exception))
            {
                // Ha a szolgáltató nem elérhető, nem tudjuk, fizetett-e. Várunk.
                logger.LogWarning(exception, "Nem ellenőrizhető rendelés: {Id}", id);
            }
        }
        return count;
    }

    // Hálózati hiba, hibás válasz vagy időtúllépés: az eredményt nem tudjuk.
    public static bool IsOffline(Exception exception)
    {
        return exception is HttpRequestException or TaskCanceledException;
    }

    private async Task<Payment?> FindOpenAsync(int orderId)
    {
        return await context.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.OrderId == orderId
                && p.State == PaymentState.Pending);
    }

    // Előbb a saját sorunk, és csak utána a hívás: így ha félúton elakadunk,
    // tudunk róla, és ugyanazzal a kulccsal folytatjuk.
    private async Task<Payment?> CreateAsync(int orderId, string userId)
    {
        Order? order = await context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
        if (order is null || !order.IsOpen)
        {
            return null;
        }
        Payment payment = new()
        {
            OrderId = orderId,
            Amount = order.Total,
            StartedAt = DateTime.Now
        };
        context.Payments.Add(payment);
        try
        {
            await context.SaveChangesAsync();
            return payment;
        }
        catch (DbUpdateException)
        {
            // Dupla kattintás: a másik kérés közben már megnyitotta.
            context.ChangeTracker.Clear();
            return await FindOpenAsync(orderId);
        }
    }

    private async Task<bool> TryBookAsync(Payment payment, PaymentResult result)
    {
        int changed = await context.Payments
            .Where(p => p.Id == payment.Id && p.State == PaymentState.Pending)
            .ExecuteUpdateAsync(set => set.SetProperty(p => p.State, result.State));
        if (changed == 0 || result.State == PaymentState.Failed)
        {
            // Nulla sor: egy másik értesítés megelőzött, az már könyvelt.
            return false;
        }
        int paid = result.Amount != payment.Amount ? 0 : await context.Orders
            .Where(o => o.Id == payment.OrderId
                && o.PaidAt == null && o.CancelledAt == null)
            .ExecuteUpdateAsync(set => set.SetProperty(o => o.PaidAt, DateTime.Now));
        if (paid == 0)
        {
            // A pénz megjött, de nincs mire könyvelni: ezt embernek kell megnéznie.
            logger.LogError("Nem könyvelt fizetés: {ProviderId}, rendelés {OrderId}, {Amount} Ft",
                payment.ProviderId, payment.OrderId, result.Amount);
            return false;
        }
        string email = await context.Orders
            .Where(o => o.Id == payment.OrderId)
            .Select(o => o.User.Email!)
            .SingleAsync();
        outbox.Add(email, $"Megjött a fizetés: {payment.OrderId}. rendelés",
            $"A {payment.OrderId}. rendelésed ki van fizetve, készítjük a csomagot.");
        await context.SaveChangesAsync();
        return true;
    }
}
