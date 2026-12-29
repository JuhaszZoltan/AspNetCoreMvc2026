using System.Globalization;
using WorkshopWeb.Files;
using WorkshopWeb.Models;

namespace WorkshopWeb.Purchasing;

// 30.3: a sorok értelmezése.
// A táblázatból árlista: megkeresi az oszlopokat, és soronként ellenőriz.
public static class PriceList
{
    public const int MaxRows = 5000;

    private static readonly string[] columns = ["Cikkszám", "Megnevezés", "Egység", "Nettó ár"];
    private static readonly CultureInfo culture = CultureInfo.GetCultureInfo("hu-HU");

    public static List<PriceImportRow> Parse(List<TableRow> table)
    {
        if (table.Count is < 2 or > MaxRows + 1)
        {
            throw new ImportFormatException(
                $"A fejléc alatt legalább 1, legfeljebb {MaxRows} sor lehet.");
        }

        // Név szerint, nem hely szerint: a beszállító bármikor beszúrhat egy oszlopot.
        string[] header = table[0].Cells;
        int[] positions = columns.Select(name => Array.FindIndex(header,
            cell => cell.Equals(name, StringComparison.OrdinalIgnoreCase))).ToArray();
        string[] missing = columns.Where((_, i) => positions[i] < 0).ToArray();
        if (missing.Length > 0)
        {
            throw new ImportFormatException($"Hiányzó oszlop: {string.Join(", ", missing)}");
        }

        List<PriceImportRow> rows = [];
        HashSet<string> codes = new(StringComparer.OrdinalIgnoreCase);
        foreach (TableRow line in table.Skip(1))
        {
            string[] values = positions
                .Select(p => p < line.Cells.Length ? line.Cells[p] : "").ToArray();
            int price = ParsePrice(values[3]);
            rows.Add(new PriceImportRow(line.Line, values[0], values[1], values[2], price)
            {
                Error = FindError(values, price) ?? (codes.Add(values[0])
                    ? null
                    : "Ez a cikkszám már szerepelt feljebb.")
            });
        }
        return rows;
    }

    private static string? FindError(string[] values, int price)
    {
        return values[0].Length is 0 or > 30 ? "A cikkszám 1–30 karakter lehet."
            : values[1].Length is 0 or > 100 ? "A megnevezés 1–100 karakter lehet."
            : values[2].Length is 0 or > 20 ? "Az egység 1–20 karakter lehet."
            : price <= 0 ? $"Nem jó ár: „{values[3]}”"
            : null;
    }

    // „5 900”, „5900,00” és „5 900 Ft” is ár. Nulla, ha nem az.
    private static int ParsePrice(string text)
    {
        string digits = string.Concat(text.Replace("Ft", "").Where(c => !char.IsWhiteSpace(c)));
        bool isPrice = decimal.TryParse(digits, NumberStyles.AllowDecimalPoint, culture,
            out decimal price) && price == decimal.Truncate(price) && price <= 10_000_000;
        return isPrice ? (int)price : 0;
    }
}
