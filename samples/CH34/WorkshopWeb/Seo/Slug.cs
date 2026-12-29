using System.Globalization;
using System.Text;

namespace WorkshopWeb.Seo;

// 31.1: a címből olvasható webcím.
public static class Slug
{
    // „Gyertyaöntés kezdőknek!” → „gyertyaontes-kezdoknek”
    public static string Create(string text)
    {
        StringBuilder slug = new();
        // Az ő betűből o és egy külön ékezet lesz, az ékezetet kihagyjuk.
        foreach (char c in text.Normalize(NormalizationForm.FormD))
        {
            if (char.IsAsciiLetterOrDigit(c))
            {
                slug.Append(char.ToLowerInvariant(c));
            }
            else if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark
                && slug.Length > 0 && slug[^1] != '-')
            {
                slug.Append('-');
            }
        }
        string result = slug.ToString().TrimEnd('-');
        return result.Length > 0 ? result : "-";
    }

    public static string WorkshopPath(int id, string title)
    {
        return $"/workshops/{id}/{Create(title)}";
    }
}
