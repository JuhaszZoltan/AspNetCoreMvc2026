using System.Text;
using SkiaSharp;
using WorkshopWeb.Files;

namespace WorkshopWeb.Tests;

// 18.1: nem kép, túl nagy kép, csonka fájl, elforgatott telefonos fotó.
public class ImageProcessorTests
{
    [Theory]
    [InlineData("<html><script>alert(1)</script></html>")]
    [InlineData("<svg xmlns='http://www.w3.org/2000/svg' onload='alert(1)'/>")]
    [InlineData("")]
    public void Normalize_NotAnImage_ReturnsNull(string content)
    {
        using MemoryStream stream = new(Encoding.UTF8.GetBytes(content));

        Assert.Null(ImageProcessor.Normalize(stream));
    }

    [Theory]
    [InlineData(3000, 2000, 1200, 800)]
    [InlineData(300, 200, 300, 200)]
    [InlineData(1080, 20000, 64, 1200)]
    public void Normalize_ShrinksOnlyLargeImages(
        int width, int height, int expectedWidth, int expectedHeight)
    {
        using MemoryStream stream = new(CreateJpeg(width, height));

        using SKBitmap result = SKBitmap.Decode(ImageProcessor.Normalize(stream));

        Assert.Equal((expectedWidth, expectedHeight), (result.Width, result.Height));
    }

    [Fact]
    public void Normalize_TruncatedFile_ReturnsNull()
    {
        byte[] jpeg = CreateJpeg(300, 200);
        using MemoryStream stream = new(jpeg[..(jpeg.Length / 2)]);

        Assert.Null(ImageProcessor.Normalize(stream));
    }

    [Fact]
    public void Normalize_PhonePhoto_IsRotatedAndLosesMetadata()
    {
        // Bal fele piros, jobb fele kék; a telefon szerint 90 fokkal el kell forgatni.
        using MemoryStream stream = new(AddExif(CreateJpeg(400, 200), orientation: 6));

        byte[] result = ImageProcessor.Normalize(stream)!;

        using SKBitmap bitmap = SKBitmap.Decode(result);
        Assert.Equal((200, 400), (bitmap.Width, bitmap.Height));
        Assert.True(bitmap.GetPixel(100, 50).Red > 200);
        Assert.True(bitmap.GetPixel(100, 350).Blue > 200);
        Assert.DoesNotContain("Exif", Encoding.ASCII.GetString(result));
    }

    public static byte[] CreateJpeg(int width, int height)
    {
        using SKBitmap bitmap = new(width, height);
        using SKCanvas canvas = new(bitmap);
        canvas.Clear(SKColors.Blue);
        using SKPaint red = new() { Color = SKColors.Red };
        canvas.DrawRect(0, 0, width / 2f, height, red);
        using SKData data = bitmap.Encode(SKEncodedImageFormat.Jpeg, 90);
        return data.ToArray();
    }

    // Egyetlen bejegyzés az EXIF-ben: hogyan tartották a telefont.
    private static byte[] AddExif(byte[] jpeg, byte orientation)
    {
        byte[] exif =
        [
            0xFF, 0xE1, 0x00, 0x22, .. "Exif\0\0"u8, .. "MM\0*"u8, 0, 0, 0, 8,
            0, 1, 0x01, 0x12, 0, 3, 0, 0, 0, 1, 0, orientation, 0, 0, 0, 0, 0, 0
        ];
        return [.. jpeg[..2], .. exif, .. jpeg[2..]];
    }
}
