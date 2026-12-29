namespace WorkshopWeb.Files;

// 18.3: egy CSV-sor a magyar Excel szabályaival.
public static class Csv
{
    // A magyar Excel pontosvesszőnél vág oszlopokra.
    private const char Separator = ';';

    public static string CreateLine(params object?[] values)
    {
        return string.Join(Separator, values.Select(value => Escape($"{value}")));
    }

    private static string Escape(string value)
    {
        // A táblázatkezelő képletnek venné, és le is futtatná.
        if (value.Length > 0 && "=+-@\t\r".Contains(value[0]))
        {
            value = $"'{value}";
        }
        bool needsQuotes = value.Contains(Separator) || value.Contains('"')
            || value.Contains('\n');
        return needsQuotes ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
    }
}
