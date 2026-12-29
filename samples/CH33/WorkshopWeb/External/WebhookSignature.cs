using System.Security.Cryptography;
using System.Text;

namespace WorkshopWeb.External;

// 21.5: az aláírás ellenőrzése.
// HMAC-SHA256 az időbélyegből és a törzsből. A kulcsot csak ketten ismerjük.
public static class WebhookSignature
{
    private static readonly TimeSpan maxAge = TimeSpan.FromMinutes(5);

    public static string Create(string secret, long timestamp, string body)
    {
        byte[] hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret),
            Encoding.UTF8.GetBytes($"{timestamp}.{body}"));
        return Convert.ToHexStringLower(hash);
    }

    public static bool IsValid(string secret, string? timestamp, string? signature,
        string body, DateTimeOffset now)
    {
        if (signature is null || !long.TryParse(timestamp, out long seconds))
        {
            return false;
        }
        // A régi, lehallgatott kérést se lehessen újra elküldeni.
        double age = Math.Abs(now.ToUnixTimeSeconds() - (double)seconds);
        if (age > maxAge.TotalSeconds)
        {
            return false;
        }
        // Állandó idejű összehasonlítás: a válaszidő nem árulja el, hány betű jó.
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(Create(secret, seconds, body)),
            Encoding.UTF8.GetBytes(signature));
    }
}
