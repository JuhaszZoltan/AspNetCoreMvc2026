namespace WorkshopWeb.Data;

// 21.4: címkék a gyorsítótárhoz: egy hívás mindent érvénytelenít, ami a címkéhez tartozik.
public static class CacheTags
{
    // Minden, ami a foglalkozások vagy a kategóriák adataiból készült.
    public const string Workshops = "workshops";
}
