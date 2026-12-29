using WorkshopWeb.Models;
using WorkshopWeb.Purchasing;

namespace WorkshopWeb.Tests;

// 30.1: minden állapot és minden lépés összes párja.
public class PurchaseFlowTests
{
    // Az összes megengedett lépés. Minden más pár tilos.
    private static readonly HashSet<(PurchaseStatus, PurchaseAction)> allowed =
    [
        (PurchaseStatus.Draft, PurchaseAction.Submit),
        (PurchaseStatus.Rejected, PurchaseAction.Submit),
        (PurchaseStatus.Submitted, PurchaseAction.Withdraw),
        (PurchaseStatus.Submitted, PurchaseAction.Approve),
        (PurchaseStatus.Submitted, PurchaseAction.Reject),
        (PurchaseStatus.Approved, PurchaseAction.Receive)
    ];

    [Fact]
    public void Allows_OnlyTheListedSteps()
    {
        foreach (PurchaseStatus status in Enum.GetValues<PurchaseStatus>())
        {
            foreach (PurchaseAction action in Enum.GetValues<PurchaseAction>())
            {
                Assert.Equal(allowed.Contains((status, action)),
                    PurchaseFlow.Allows(status, action));
            }
        }
    }
}
