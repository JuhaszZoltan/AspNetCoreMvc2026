using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using WorkshopWeb.Data;

namespace WorkshopWeb.Mail;

// 24.1: elakadt-e a levelezés?
// Az oldal levelezőszerver nélkül is működik, ezért ez csak Degraded, nem Unhealthy.
public class OutboxHealthCheck(ApplicationDbContext context, TimeProvider time) : IHealthCheck
{
    private static readonly TimeSpan patience = TimeSpan.FromMinutes(15);

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext healthContext, CancellationToken cancellationToken = default)
    {
        DateTime limit = time.GetLocalNow().DateTime - patience;
        // Ha a feladása óta elment egy másik levél, akkor a sor halad,
        // csak ezzel az eggyel van baj (például rossz a címe).
        bool isStuck = await context.OutboxMessages
            .Where(m => m.SentAt == null && m.Attempts < OutboxSender.MaxAttempts
                && m.CreatedAt < limit)
            .AnyAsync(m => !context.OutboxMessages.Any(sent => sent.SentAt > m.CreatedAt),
                cancellationToken);
        return isStuck
            ? HealthCheckResult.Degraded("Negyedórája vár egy levél, és azóta egy sem ment el.")
            : HealthCheckResult.Healthy();
    }
}
