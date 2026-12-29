using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using CsvHelper;

namespace WorkshopWeb.Files;

// 30.3: a feltöltött táblázat beolvasása.
// CSV-ből és Excel-fájlból is ugyanazt adja: sorokat, bennük szövegeket.
public static class TableReader
{
    private static readonly CultureInfo culture = CultureInfo.GetCultureInfo("hu-HU");

    public static List<TableRow> Read(byte[] content, string fileName)
    {
        try
        {
            return Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".csv" => ReadCsv(content),
                ".xlsx" => ReadExcel(content),
                _ => throw new ImportFormatException("CSV vagy XLSX fájlt tölts fel.")
            };
        }
        catch (Exception exception) when (exception is not ImportFormatException)
        {
            // Átnevezett kép, félbeszakadt letöltés, lezáratlan idézőjel…
            throw new ImportFormatException("Ez a fájl sérült, vagy nem táblázat.");
        }
    }

    private static List<TableRow> ReadCsv(byte[] content)
    {
        // Az elválasztójelet az első sorokból találja ki: vessző, pontosvessző, tabulátor…
        CsvReaderOptions options = new()
        {
            HasHeader = false,
            TrimWhitespace = true,
            TrackLineNumbers = true,
            MalformedData = CsvMalformedDataHandling.Throw
        };
        using CsvReader reader = CsvReader.FromText(Decode(content), options);
        List<TableRow> rows = [];
        while (reader.Read())
        {
            string[] cells = Enumerable.Range(0, reader.FieldCount)
                .Select(reader.GetString).ToArray();
            rows.Add(new TableRow((int)reader.LineNumber, cells));
        }
        return rows;
    }

    // Az Excel sima „CSV” mentése nem UTF-8, hanem a régi közép-európai kódlap.
    private static string Decode(byte[] content)
    {
        try
        {
            UTF8Encoding strict = new(encoderShouldEmitUTF8Identifier: false,
                throwOnInvalidBytes: true);
            return strict.GetString(content).TrimStart('\uFEFF');
        }
        catch (DecoderFallbackException)
        {
            return Encoding.GetEncoding(1250).GetString(content);
        }
    }

    private static List<TableRow> ReadExcel(byte[] content)
    {
        using MemoryStream stream = new(content);
        using XLWorkbook workbook = new(stream);
        IXLRange? range = workbook.Worksheets.First().RangeUsed();
        if (range is null)
        {
            return [];
        }
        return range.Rows()
            .Where(row => !row.IsEmpty())
            .Select(row => new TableRow(row.RowNumber(), row.Cells()
                .Select(cell => cell.CachedValue.ToString(culture).Trim())
                .ToArray()))
            .ToList();
    }
}
