using WorkshopWeb.Files;

namespace WorkshopWeb.Tests;

// 18.3: pontosvessző, idézőjel, sortörés, képletnek látszó szöveg.
public class CsvTests
{
    [Theory]
    [InlineData("Korongozás", "Korongozás")]
    [InlineData("tű; cérna", "\"tű; cérna\"")]
    [InlineData("a \"nagy\" bögre", "\"a \"\"nagy\"\" bögre\"")]
    [InlineData("két\nsor", "\"két\nsor\"")]
    [InlineData("=1+1", "'=1+1")]
    [InlineData("@SUM(A1:A9)", "'@SUM(A1:A9)")]
    [InlineData("", "")]
    public void CreateLine_EscapesSpecialValues(string value, string expected)
    {
        Assert.Equal($"1;{expected}", Csv.CreateLine(1, value));
    }
}
