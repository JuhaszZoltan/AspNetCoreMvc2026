using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace WorkshopWeb.Monitoring;

// 24.4: saját mérőszám.
// Amit csak mi tudunk megmérni: a keretrendszer a kérést látja, a jelentkezést nem.
public static class AppTelemetry
{
    public const string Name = "WorkshopWeb";

    private static readonly Meter meter = new(Name);

    public static readonly ActivitySource Source = new(Name);

    public static readonly Counter<int> Bookings =
        meter.CreateCounter<int>("korong.bookings", description: "Jelentkezések");

    public static readonly Counter<int> Mails =
        meter.CreateCounter<int>("korong.mails", description: "Levélküldések");
}
