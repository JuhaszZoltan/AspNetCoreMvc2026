using System.Text;
using ClosedXML.Excel;
using WorkshopWeb.Files;
using WorkshopWeb.Models;
using WorkshopWeb.Purchasing;

namespace WorkshopWeb.Tests;

// 30.3: kódolások, elválasztók, hibás sorok.
public class PriceListTests
{
    private const string Header = "Cikkszám;Megnevezés;Egység;Nettó ár\r\n";

    [Fact]
    public void Csv_AnyEncodingAndSeparator_GivesTheSameRows()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        const string text = Header + "MZ-07;Kékesszürke őrölt máz;1 l;7800\r\n";
        byte[][] files =
        [
            Encoding.UTF8.GetBytes(text),
            [.. Encoding.UTF8.Preamble, .. Encoding.UTF8.GetBytes(text)],
            Encoding.GetEncoding(1250).GetBytes(text),
            Encoding.UTF8.GetBytes(text.Replace(';', ',')),
            Encoding.UTF8.GetBytes(text.Replace(';', '\t'))
        ];

        foreach (byte[] file in files)
        {
            Assert.Equal([new PriceImportRow(2, "MZ-07", "Kékesszürke őrölt máz", "1 l", 7800)],
                Parse(file, "arak.csv"));
        }
    }

    [Fact]
    public void Excel_NumberCells_GiveTheSameRows()
    {
        using XLWorkbook workbook = new();
        IXLWorksheet sheet = workbook.AddWorksheet("Árak");
        sheet.Cell("A1").Value = "Nettó ár";
        sheet.Cell("B1").Value = "Megjegyzés";
        sheet.Cell("C1").Value = "Cikkszám";
        sheet.Cell("D1").Value = "Egység";
        sheet.Cell("E1").Value = "Megnevezés";
        sheet.Cell("A2").Value = 1290;
        sheet.Cell("C2").Value = 1001;
        sheet.Cell("D2").Value = "100 g";
        sheet.Cell("E2").Value = "Gyapjúfonal";
        using MemoryStream stream = new();
        workbook.SaveAs(stream);

        Assert.Equal([new PriceImportRow(2, "1001", "Gyapjúfonal", "100 g", 1290)],
            Parse(stream.ToArray(), "Árlista.XLSX"));
    }

    [Theory]
    [InlineData("5900", 5900)]
    [InlineData("5 900", 5900)]
    [InlineData("5 900 Ft", 5900)]
    [InlineData("5900,00", 5900)]
    [InlineData("5900,50", null)]
    [InlineData("-5900", null)]
    [InlineData("0", null)]
    [InlineData("", null)]
    [InlineData("kérdezd meg", null)]
    [InlineData("99999999999999999999999999999999", null)]
    public void Price_IsReadOrReported(string text, int? expected)
    {
        PriceImportRow row = ParseText(Header + $"A;Agyag;db;{text}\n").Single();

        Assert.Equal(expected is null, row.Error is not null);
        Assert.Equal(expected ?? 0, row.Price);
    }

    [Fact]
    public void WrongRows_AreReportedWithTheirLine()
    {
        List<PriceImportRow> rows = ParseText(Header
            + "A-1;Agyag;db;100\n"
            + "\n"
            + "a-1;Agyag újra;db;100\n"
            + ";Név;db;100\n"
            + "B-1\n");

        Assert.Equal([(2, false), (4, true), (5, true), (6, true)],
            rows.Select(r => (r.Line, r.Error is not null)));
    }

    [Theory]
    [InlineData("Cikkszám;Egység;Nettó ár\nA;db;1\n", "Hiányzó oszlop: Megnevezés")]
    [InlineData(Header, "A fejléc alatt legalább 1")]
    [InlineData("", "A fejléc alatt legalább 1")]
    [InlineData(Header + "A;\"Agyag;db;1\n", "Ez a fájl sérült")]
    public void WrongFile_IsRejected(string text, string message)
    {
        ImportFormatException exception =
            Assert.Throws<ImportFormatException>(() => ParseText(text));
        Assert.StartsWith(message, exception.Message);
    }

    [Theory]
    [InlineData("kep.xlsx")]
    [InlineData("kep.png")]
    public void NotATable_IsRejected(string fileName)
    {
        Assert.Throws<ImportFormatException>(() => Parse([0x89, 0x50, 0x4E, 0x47], fileName));
    }

    private static List<PriceImportRow> ParseText(string text)
    {
        return Parse(Encoding.UTF8.GetBytes(text), "arak.csv");
    }

    private static List<PriceImportRow> Parse(byte[] content, string fileName)
    {
        return PriceList.Parse(TableReader.Read(content, fileName));
    }
}
