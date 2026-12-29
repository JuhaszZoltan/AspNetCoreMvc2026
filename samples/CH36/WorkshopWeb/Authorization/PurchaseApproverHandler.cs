using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using WorkshopWeb.Models;

namespace WorkshopWeb.Authorization;

// 30.1: a jóváhagyó joga összeghatárhoz kötött.
public class PurchaseApproverHandler(UserManager<AppUser> userManager)
    : AuthorizationHandler<PurchaseApproverRequirement, Purchase>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context,
        PurchaseApproverRequirement requirement, Purchase purchase)
    {
        // Az adatbázisból, nem a sütiből: a visszavont keret azonnal él.
        AppUser? user = await userManager.GetUserAsync(context.User);
        if (user is not null
            && user.Id != purchase.SubmittedById
            && user.ApprovalLimit >= purchase.Total)
        {
            context.Succeed(requirement);
        }
    }
}
