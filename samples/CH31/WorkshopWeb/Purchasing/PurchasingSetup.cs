using System.Text;
using Microsoft.AspNetCore.Authorization;
using WorkshopWeb.Authorization;

namespace WorkshopWeb.Purchasing;

// 29.1: a beszerzés szolgáltatásai.
public static class PurchasingSetup
{
    public static IServiceCollection AddPurchasing(this IServiceCollection services)
    {
        services.AddScoped<PurchaseService>();
        services.AddScoped<ApprovalService>();
        services.AddScoped<PriceImportService>();
        // A régi kódlapok (1250) külön kérésre töltődnek be.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        // Scoped, mert a UserManager is az.
        services.AddScoped<IAuthorizationHandler, PurchaseApproverHandler>();
        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.ApprovePurchase,
                policy => policy.AddRequirements(new PurchaseApproverRequirement()));
        return services;
    }
}
