namespace WorkshopWeb.Data;

// 28.4: hibák, amelyeknél érdemes újrakezdeni.
public static class SqlErrors
{
    // Temporal table: egy később indult tranzakció megelőzött. Újrakezdve jó.
    public static readonly int[] Retryable = [13535];
}
