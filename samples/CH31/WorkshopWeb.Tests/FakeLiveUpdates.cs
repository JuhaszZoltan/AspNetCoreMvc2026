using WorkshopWeb.Services;

namespace WorkshopWeb.Tests;

// 22.3: megjegyzi, mit küldtek volna ki.
public class FakeLiveUpdates : ILiveUpdates
{
    public List<string> Calls { get; } = [];

    public Task SeatsChangedAsync(int workshopId)
    {
        Calls.Add($"szabad helyek {workshopId}");
        return Task.CompletedTask;
    }

    public Task BookingArrivedAsync(int workshopId, string userId)
    {
        Calls.Add($"új jelentkezés {workshopId}");
        return Task.CompletedTask;
    }
}
