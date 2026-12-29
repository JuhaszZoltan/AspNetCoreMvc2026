namespace WorkshopWeb.Purchasing;

// 29.1: a beszerzés szolgáltatásai.
public static class PurchasingSetup
{
    public static IServiceCollection AddPurchasing(this IServiceCollection services)
    {
        services.AddScoped<PurchaseService>();
        return services;
    }
}
