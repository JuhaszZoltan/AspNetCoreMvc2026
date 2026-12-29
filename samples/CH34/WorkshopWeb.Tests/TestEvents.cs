using Microsoft.Extensions.DependencyInjection;
using WorkshopWeb.Events;

namespace WorkshopWeb.Tests;

// 34.4: segéd azokhoz a tesztekhez, amelyeket az esemény nem érdekel.
public static class TestEvents
{
    // Olyan küldő, amelyre senki nem figyel.
    public static EventPublisher NobodyListens { get; } =
        new(new ServiceCollection().BuildServiceProvider());
}
