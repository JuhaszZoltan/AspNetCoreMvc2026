using System.Diagnostics;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Controllers;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace WorkshopWeb.Monitoring;

// 24.3–24.4: az OpenTelemetry beállítása.
public static class TelemetrySetup
{
    public static void AddTelemetry(this WebApplicationBuilder builder)
    {
        // Csak akkor, ha van hová küldeni.
        if (builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] is null)
        {
            return;
        }
        builder.Services.AddOpenTelemetry()
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation(options =>
                {
                    // Az állapotjelzés és a css, js, kép csak zaj lenne.
                    options.Filter = context =>
                        !context.Request.Path.StartsWithSegments("/health")
                        && !Path.HasExtension(context.Request.Path);
                    options.EnrichWithHttpResponse = (activity, response) =>
                        activity.DisplayName = GetActionName(response.HttpContext)
                            ?? activity.DisplayName;
                })
                .AddHttpClientInstrumentation()
                // A háttérmunkások lekérdezgetése is zaj: kérés nélkül nem érdekel.
                .AddSqlClientInstrumentation(options =>
                    options.Filter = _ => Activity.Current is not null)
                .AddSource(AppTelemetry.Name))
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddMeter(AppTelemetry.Name))
            .WithLogging()
            .UseOtlpExporter();
    }

    // Az MVC minden oldala ugyanaz az útvonalminta: {controller}/{action}/{id?}.
    // A mérésekben ezért az action nevét is megadjuk.
    public static void UseActionNameInMetrics(this WebApplication app)
    {
        app.Use((context, next) =>
        {
            if (GetActionName(context) is string name)
            {
                context.Features.Get<IHttpMetricsTagsFeature>()?.Tags
                    .Add(new("mvc.action", name));
            }
            return next(context);
        });
    }

    private static string? GetActionName(HttpContext context)
    {
        ControllerActionDescriptor? action = context.GetEndpoint()?.Metadata
            .GetMetadata<ControllerActionDescriptor>();
        return action is null
            ? null
            : $"{context.Request.Method} {action.ControllerName}/{action.ActionName}";
    }
}
