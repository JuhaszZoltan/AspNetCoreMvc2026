using WorkshopWeb.Events;

namespace WorkshopWeb.Features.Waitlist;

// 32.3: a funkció bejegyzése.
// Ha a várólistára nincs szükség: ezt a mappát kell törölni, és a hívását a Program.cs-ben.
public static class WaitlistSetup
{
    public static void AddWaitlist(this IServiceCollection services)
    {
        services.AddScoped<JoinWaitlistHandler>();
        services.AddScoped<IEventHandler<SeatsFreed>, NotifyWaitlist>();
    }
}
