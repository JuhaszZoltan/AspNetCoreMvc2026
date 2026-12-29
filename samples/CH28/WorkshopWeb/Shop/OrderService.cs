using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Mail;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Shop;

// 25.5: a rendelés szabályai. A készlet, a kosár és a rendelés egy tranzakcióban változik.
public class OrderService(
    ApplicationDbContext context, Outbox outbox, ILogger<OrderService> logger)
{
    public async Task<List<Order>> GetByUserAsync(string userId)
    {
        return await context.Orders
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.Id)
            .ToListAsync();
    }

    public async Task<List<PickupPoint>> GetPickupPointsAsync()
    {
        return await context.PickupPoints.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
    }

    // null, ha nincs ilyen, vagy másé.
    public async Task<Order?> FindAsync(int id, string userId)
    {
        return await context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
    }

    // A készlet visszakerül. false, ha már fizetett, vagy már lemondták.
    public async Task<bool> CancelAsync(int id)
    {
        bool cancelled = await context.InTransactionAsync(() => TryCancelAsync(id));
        if (cancelled)
        {
            logger.LogInformation("Lemondott rendelés: {Id}", id);
        }
        return cancelled;
    }

    private async Task<bool> TryCancelAsync(int id)
    {
        int changed = await context.Orders
            .Where(o => o.Id == id && o.PaidAt == null && o.CancelledAt == null)
            .ExecuteUpdateAsync(set => set.SetProperty(o => o.CancelledAt, DateTime.Now));
        if (changed == 0)
        {
            return false;
        }
        List<OrderItem> items = await context.OrderItems
            .AsNoTracking()
            .Where(i => i.OrderId == id)
            .OrderBy(i => i.ProductId)
            .ToListAsync();
        foreach (OrderItem item in items)
        {
            // A közben törölt termék készlete is: egyszer visszaállíthatják.
            await context.Products
                .IgnoreQueryFilters([QueryFilters.SoftDelete])
                .Where(p => p.Id == item.ProductId)
                .ExecuteUpdateAsync(set => set.SetProperty(
                    p => p.Stock, p => p.Stock + item.Quantity));
        }
        return true;
    }

    // A vevő kosarából rendelés lesz. OrderRejectedException, ha nem lehet.
    public async Task<int> PlaceAsync(string userId, CheckoutViewModel form)
    {
        int id = await context.InTransactionAsync(() => TryPlaceAsync(userId, form));
        logger.LogInformation("Új rendelés: {Id}", id);
        return id;
    }

    private async Task<int> TryPlaceAsync(string userId, CheckoutViewModel form)
    {
        // Amit közben töröltek, azt a kosár oldala sem mutatta.
        await context.CartItems
            .IgnoreQueryFilters([QueryFilters.SoftDelete])
            .Where(i => i.UserId == userId && i.Product.DeletedAt != null)
            .ExecuteDeleteAsync();
        List<CartItem> cart = await context.CartItems
            .AsNoTracking()
            .Include(i => i.Product)
            .Where(i => i.UserId == userId)
            .OrderBy(i => i.ProductId)
            .ToListAsync();
        // A kosár törlése az első lépés: a kétszer elküldött űrlap itt akad el.
        int removed = await context.CartItems
            .Where(i => i.UserId == userId)
            .ExecuteDeleteAsync();
        if (cart.Count == 0 || removed != cart.Count)
        {
            throw new OrderRejectedException(
                "A kosarad üres. Ha az előbb már elküldted, nézd meg a rendeléseidet.");
        }
        if (cart.Sum(i => i.Quantity * i.Product.Price) != form.ExpectedTotal)
        {
            throw new OrderRejectedException(
                "Közben változott a kosár vagy egy ár. Nézd át újra a végösszeget.");
        }
        foreach (CartItem item in cart)
        {
            // Egyetlen utasítás ellenőriz és von le, nem fér közé másik vevő.
            int changed = await context.Products
                .Where(p => p.Id == item.ProductId && p.Stock >= item.Quantity)
                .ExecuteUpdateAsync(set => set.SetProperty(
                    p => p.Stock, p => p.Stock - item.Quantity));
            if (changed == 0)
            {
                throw new OrderRejectedException(
                    $"Ennyi már nincs belőle: {item.Product.Name}.");
            }
        }

        Order order = new()
        {
            UserId = userId,
            CreatedAt = DateTime.Now,
            Name = form.Name!,
            Address = await GetAddressAsync(form),
            Items = cart.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                UnitPrice = i.Product.Price,
                Quantity = i.Quantity
            }).ToList()
        };
        context.Orders.Add(order);
        AppUser user = await context.Users.SingleAsync(u => u.Id == userId);
        await context.SaveChangesAsync();
        outbox.Add(user.Email!, $"Rendelés: {order.Id}",
            $"""
            Kedves {order.Name}!

            Megkaptuk a rendelésedet, a száma {order.Id}.
            Végösszeg: {order.Total:N0} Ft.
            """);
        await context.SaveChangesAsync();
        return order.Id;
    }

    // A rendelésbe az átvevőpontnak is a másolata kerül: később elköltözhet.
    private async Task<string> GetAddressAsync(CheckoutViewModel form)
    {
        if (form.PickupPointId is null)
        {
            return form.Address!;
        }
        PickupPoint point = await context.PickupPoints.FindAsync(form.PickupPointId)
            ?? throw new OrderRejectedException("Ez az átvevőpont megszűnt, válassz másikat.");
        return $"Átvevőpont: {point.Name}, {point.Address}";
    }
}
