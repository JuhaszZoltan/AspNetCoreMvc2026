using WorkshopWeb.Models;

namespace WorkshopWeb.Purchasing;

// 30.1: az állapotgép: melyik állapotból melyik lépés hová visz.
// A folyamat rajza: melyik állapotból melyik lépés hová visz.
// Amelyik pár nincs benne, az a lépés abból az állapotból tilos.
public static class PurchaseFlow
{
    private static readonly Dictionary<(PurchaseStatus, PurchaseAction), PurchaseStatus> steps = new()
    {
        [(PurchaseStatus.Draft, PurchaseAction.Submit)] = PurchaseStatus.Submitted,
        [(PurchaseStatus.Rejected, PurchaseAction.Submit)] = PurchaseStatus.Submitted,
        [(PurchaseStatus.Submitted, PurchaseAction.Withdraw)] = PurchaseStatus.Draft,
        [(PurchaseStatus.Submitted, PurchaseAction.Approve)] = PurchaseStatus.Approved,
        [(PurchaseStatus.Submitted, PurchaseAction.Reject)] = PurchaseStatus.Rejected,
        [(PurchaseStatus.Approved, PurchaseAction.Receive)] = PurchaseStatus.Received
    };

    public static bool Allows(PurchaseStatus from, PurchaseAction action)
    {
        return steps.ContainsKey((from, action));
    }

    public static PurchaseStatus Next(PurchaseStatus from, PurchaseAction action)
    {
        return steps[(from, action)];
    }

    // Beküldés után már nem: a jóváhagyó azt hagyja jóvá, amit lát.
    public static bool CanEdit(PurchaseStatus status)
    {
        return status is PurchaseStatus.Draft or PurchaseStatus.Rejected;
    }
}
