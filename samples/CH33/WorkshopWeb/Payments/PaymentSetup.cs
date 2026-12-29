using Microsoft.Extensions.Options;

namespace WorkshopWeb.Payments;

// 26.2: a fizetés szolgáltatásai. A PayPalra váltás (26.6) itt egyetlen típusnév.
public static class PaymentSetup
{
    public static IServiceCollection AddPayments(this IServiceCollection services)
    {
        services.AddOptions<PaymentOptions>()
            .BindConfiguration("Payments")
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddHttpClient<IPaymentProvider, TestPayProvider>((provider, client) =>
        {
            PaymentOptions options =
                provider.GetRequiredService<IOptions<PaymentOptions>>().Value;
            client.BaseAddress = options.ApiUrl;
            client.Timeout = TimeSpan.FromSeconds(10);
            client.DefaultRequestHeaders.Add("X-Api-Key", options.ApiKey);
        });
        services.AddScoped<PaymentService>();
        services.AddHostedService<UnpaidOrderWorker>();
        return services;
    }
}
