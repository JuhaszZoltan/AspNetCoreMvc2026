using Microsoft.Extensions.Options;
using WorkshopWeb.Payments;

namespace WorkshopWeb.Middleware;

// 19.5: biztonsági fejlécek és a tartalombiztonsági szabály (CSP).
public class SecurityHeadersMiddleware(
    RequestDelegate next, IWebHostEnvironment environment,
    IOptions<PaymentOptions> payments)
{
    private readonly string policy = CreatePolicy(
        environment.IsDevelopment(), payments.Value.PageOrigin);

    public async Task InvokeAsync(HttpContext context)
    {
        IHeaderDictionary headers = context.Response.Headers;
        headers.ContentSecurityPolicy = policy;
        headers.XContentTypeOptions = "nosniff";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        await next(context);
    }

    private static string CreatePolicy(bool isDevelopment, Uri paymentPage)
    {
        List<string> rules =
        [
            "default-src 'self'",
            // A Bootstrap ikonjai a css-be ágyazott képek.
            "img-src 'self' data:",
            "object-src 'none'",
            "base-uri 'self'",
            "frame-ancestors 'none'",
            // Az űrlap válaszának átirányítására is vonatkozik.
            "form-action 'self' https://accounts.google.com "
                + paymentPage.GetLeftPart(UriPartial.Authority)
        ];
        if (isDevelopment)
        {
            // A Visual Studio frissítő kapcsolata másik porton él.
            rules.Add("connect-src 'self' ws: wss: http://localhost:*");
        }
        return string.Join("; ", rules);
    }
}
