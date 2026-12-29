using SkiaSharp;

namespace WorkshopWeb.Files;

// 18.1: a feltöltés ellenőrzése.
// A feltöltött képből mindig új képet rajzol: ami nem képpont, elvész.
public static class ImageProcessor
{
    public const string Extension = ".webp";
    private const int MaxSize = 1200;
    private const long MaxPixels = 50_000_000;

    // null, ha nem kép, sérült, vagy kibontva túl nagy lenne.
    public static byte[]? Normalize(Stream stream)
    {
        using SKCodec? codec = SKCodec.Create(stream);
        if (codec is null || (long)codec.Info.Width * codec.Info.Height > MaxPixels)
        {
            return null;
        }
        using SKBitmap source = new(codec.Info);
        if (codec.GetPixels(source.Info, source.GetPixels()) != SKCodecResult.Success)
        {
            return null;
        }
        using SKBitmap result = Draw(source, GetRotation(codec.EncodedOrigin));
        using SKData data = result.Encode(SKEncodedImageFormat.Webp, 80);
        return data.ToArray();
    }

    // Kicsinyít és álló helyzetbe fordít, egy lépésben.
    private static SKBitmap Draw(SKBitmap source, int degrees)
    {
        bool isSideways = degrees % 180 != 0;
        int width = isSideways ? source.Height : source.Width;
        int height = isSideways ? source.Width : source.Height;
        float scale = Math.Min(1f, (float)MaxSize / Math.Max(width, height));

        SKBitmap result = new(
            Math.Max(1, (int)(width * scale)), Math.Max(1, (int)(height * scale)));
        using SKCanvas canvas = new(result);
        using SKImage image = SKImage.FromBitmap(source);
        canvas.Translate(result.Width / 2f, result.Height / 2f);
        canvas.RotateDegrees(degrees);
        canvas.Scale(scale);
        canvas.DrawImage(image, -source.Width / 2f, -source.Height / 2f,
            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
        return result;
    }

    // A telefon nem forgatja el a képet, csak feljegyzi, hogyan tartotta a kéz.
    private static int GetRotation(SKEncodedOrigin origin)
    {
        return origin switch
        {
            SKEncodedOrigin.RightTop => 90,
            SKEncodedOrigin.BottomRight => 180,
            SKEncodedOrigin.LeftBottom => 270,
            _ => 0
        };
    }
}
