#:property PublishAot=false
// Ugyanaz a kérés a régi és az új oldalnak, és a lényeg összevetése:
// dotnet run tools/compare.cs http://localhost:8095 https://localhost:7170
using System.Net;
using System.Text.RegularExpressions;

(string Old, string New)[] fields =
    [("uzenet", "message"), ("maradek", "balance"), ("lejar", "expires")];

// Élesben ide a tábla összes kódja jön.
List<string> codes = [.. Enumerable.Range(1, 240).Select(n => $"U{n * 37:00000}")];
codes.AddRange(["", "nincs", "u00074", " U00074 ", "UOOO74"]);

using HttpClient client = new();
int different = 0;
foreach (string code in codes)
{
    string path = $"/Utalvany/Ellenorzes?kod={Uri.EscapeDataString(code)}";
    string oldPage = await client.GetStringAsync(args[0] + path);
    string newPage = await client.GetStringAsync(args[1] + path);
    if (Read(oldPage, "uzenet") == "" || Read(newPage, "message") == "")
    {
        throw new InvalidOperationException(
            $"„{code}”: az egyik oldalon nincs üzenet. Jó a két cím sorrendje?");
    }
    string oldText = string.Join(" | ", fields.Select(f => Read(oldPage, f.Old)));
    string newText = string.Join(" | ", fields.Select(f => Read(newPage, f.New)));
    if (oldText != newText)
    {
        different++;
        Console.WriteLine($"„{code}”: régi: {oldText}, új: {newText}");
    }
}
Console.WriteLine($"{codes.Count} kérésből {different} eltérő.");

// A számok tagolása és a dátum végi pont nem számít eltérésnek.
static string Read(string html, string id)
{
    string value = Regex.Match(html, $"id=\"{id}\"[^>]*>([^<]*)<").Groups[1].Value;
    return Regex.Replace(WebUtility.HtmlDecode(value), @"(?<=[\d.])\s|\.$", "");
}
