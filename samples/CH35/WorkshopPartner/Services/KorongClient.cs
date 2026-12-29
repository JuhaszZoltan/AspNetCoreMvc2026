using System.Text.Json;
using WorkshopPartner.Models;

namespace WorkshopPartner.Services;

// 14.6: típusos kliens. Ha a másik oldal áll, ez az oldal akkor is megjelenik.
public class KorongClient(HttpClient httpClient, ILogger<KorongClient> logger)
{
    // null, ha a Korong most nem válaszol.
    public async Task<WorkshopPage?> SearchAsync(string? search)
    {
        string url = $"api/workshops?search={Uri.EscapeDataString(search ?? "")}";
        try
        {
            return await httpClient.GetFromJsonAsync<WorkshopPage>(url);
        }
        catch (Exception exception) when (exception
            is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(exception, "A Korong API nem elérhető: {Url}", url);
            return null;
        }
    }

    public Uri GetDetailsUrl(int id)
    {
        return new Uri(httpClient.BaseAddress!, $"workshops/details/{id}");
    }
}
