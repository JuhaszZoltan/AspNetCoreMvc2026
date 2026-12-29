using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace WorkshopWeb.Tests;

// 19.3: a hitelesítő alkalmazás helyett számolja ki a kódot.
public static class TwoFactorHelper
{
    // Bekapcsolja, és visszaadja az első tartalék kódot.
    public static async Task<string> EnableAsync(HttpClient client)
    {
        string page = await client.GetStringAsync("/twofactor");
        string key = Regex.Match(page, "<code>([A-Z2-7]+)</code>").Groups[1].Value;
        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(client,
            "/twofactor", "/twofactor/enable", new() { ["Code"] = CreateCode(key) });
        string html = await response.Content.ReadAsStringAsync();
        return Regex.Match(html, "<li>([0-9A-Z]+-[0-9A-Z]+)</li>").Groups[1].Value;
    }

    // Ugyanaz, amit a telefon számol (RFC 6238): kulcs + 30 másodperces sorszám.
    private static string CreateCode(string key)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        string bits = string.Concat(
            key.Select(c => alphabet.IndexOf(c).ToString("b5")));
        byte[] secret = bits.Chunk(8).Where(chunk => chunk.Length == 8)
            .Select(chunk => Convert.ToByte(new string(chunk), 2)).ToArray();
        byte[] counter = BitConverter.GetBytes(
            DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30);
        Array.Reverse(counter);
        byte[] hash = HMACSHA1.HashData(secret, counter);
        int offset = hash[^1] & 15;
        int number = ((hash[offset] & 127) << 24) | (hash[offset + 1] << 16)
            | (hash[offset + 2] << 8) | hash[offset + 3];
        return (number % 1_000_000).ToString("d6");
    }
}
