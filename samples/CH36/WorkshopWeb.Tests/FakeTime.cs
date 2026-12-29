namespace WorkshopWeb.Tests;

// 32.6: állítható óra: a teszt nem vár húsz másodpercet.
public class FakeTime : TimeProvider
{
    private DateTimeOffset now = DateTimeOffset.Now;

    public override DateTimeOffset GetUtcNow() => now.ToUniversalTime();

    public void Advance(TimeSpan time)
    {
        now += time;
    }
}
