using System.Globalization;

namespace WorkshopWeb.Localization;

// 31.4: a két nyelv és a címük.
public static class Languages
{
    // Az angol oldalak címének eleje.
    public const string EnglishPrefix = "/en";

    public const string HungarianCulture = "hu-HU";
    public const string EnglishCulture = "en-GB";

    public static bool IsEnglish =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en";

    // Ha nincs fordítás, inkább magyarul, mint sehogy.
    public static string Choose(string hungarian, string? english)
    {
        return IsEnglish && !string.IsNullOrEmpty(english) ? english : hungarian;
    }
}
