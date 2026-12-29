using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Authorization;
using WorkshopWeb.Data;
using WorkshopWeb.Mail;
using WorkshopWeb.Models;

namespace WorkshopWeb.Purchasing;

// 30.1: egy lépés végrehajtása: állapot, napló és levél együtt.
public class ApprovalService(
    ApplicationDbContext context, Outbox outbox, IAuthorizationService authorization)
{
    public async Task<List<Purchase>> GetWaitingAsync()
    {
        return await context.Purchases
            .AsNoTracking()
            .Include(p => p.Supplier)
            .Include(p => p.SubmittedBy)
            .Include(p => p.Items)
            .Where(p => p.Status == PurchaseStatus.Submitted)
            .OrderBy(p => p.NeededBy)
            .ToListAsync();
    }

    public async Task<bool> CanApproveAsync(ClaimsPrincipal user, Purchase purchase)
    {
        AuthorizationResult result = await authorization.AuthorizeAsync(
            user, purchase, Policies.ApprovePurchase);
        return result.Succeeded;
    }

    // Csak a folyamatot nézi; hogy ki léphet, azt a hívó dönti el.
    public async Task<StepResult> StepAsync(
        Purchase purchase, PurchaseStep step, string userId)
    {
        if (!PurchaseFlow.Allows(purchase.Status, step.Kind))
        {
            return StepResult.NotAllowed;
        }
        if (step.Kind == PurchaseAction.Reject && string.IsNullOrWhiteSpace(step.Reason))
        {
            return StepResult.ReasonMissing;
        }

        purchase.Status = PurchaseFlow.Next(purchase.Status, step.Kind);
        if (step.Kind == PurchaseAction.Submit)
        {
            purchase.SubmittedById = userId;
        }
        purchase.Events.Add(new PurchaseEvent
        {
            Action = step.Kind, UserId = userId,
            Reason = step.Reason, CreatedAt = DateTime.Now
        });
        Notify(purchase, step);
        return await SaveAsync(purchase, step.Version);
    }

    // A levél a lépéssel egy mentésben: vagy mindkettő megvan, vagy egyik sem.
    private void Notify(Purchase purchase, PurchaseStep step)
    {
        string? decision = step.Kind switch
        {
            PurchaseAction.Approve => "jóváhagyták",
            PurchaseAction.Reject => $"elutasították: {step.Reason}",
            _ => null
        };
        if (decision is not null)
        {
            outbox.Add(purchase.CreatedBy.Email!, $"Anyagrendelés: {purchase.Id}",
                $"A(z) {purchase.Supplier.Name} rendelésedet {decision}");
        }
    }

    private async Task<StepResult> SaveAsync(Purchase purchase, byte[] version)
    {
        context.Entry(purchase).Property(p => p.Version).OriginalValue = version;
        try
        {
            await context.SaveChangesAsync();
            return StepResult.Done;
        }
        catch (DbUpdateConcurrencyException)
        {
            // A félbemaradt módosítás ne menjen rá a következő mentésre.
            context.ChangeTracker.Clear();
            return StepResult.Changed;
        }
    }
}
