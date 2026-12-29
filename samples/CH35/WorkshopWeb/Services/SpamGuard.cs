using System.Globalization;
using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;

namespace WorkshopWeb.Services;

// 31.3: levélszemét ellen, képrejtvény nélkül.
// Mikor nyitották meg az űrlapot? Titkosítva utazik, a látogató nem írhatja át.
public class SpamGuard(IDataProtectionProvider provider, TimeProvider time)
{
    private static readonly TimeSpan fastest = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan slowest = TimeSpan.FromHours(12);

    private readonly IDataProtector protector = provider.CreateProtector("contact-form");

    public string CreateStamp()
    {
        return protector.Protect(
            time.GetUtcNow().ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture));
    }

    // Ember nem tölt ki egy űrlapot három másodperc alatt,
    // a tegnap lementett oldalt pedig program küldi el újra.
    public bool IsHumanPace(string? stamp)
    {
        try
        {
            long seconds = long.Parse(
                protector.Unprotect(stamp ?? ""), CultureInfo.InvariantCulture);
            TimeSpan age = time.GetUtcNow() - DateTimeOffset.FromUnixTimeSeconds(seconds);
            return age >= fastest && age <= slowest;
        }
        catch (CryptographicException)
        {
            return false;
        }
    }
}
