using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;

namespace WorkshopWeb.Tests;

// 18.: képfeltöltés és CSV-letöltés az oldalakon át.
public class FileTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Upload_Image_AppearsOnDetailsPage()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        HttpClient client = await factory.CreateStaffClientAsync();

        await UploadAsync(client, id, ImageProcessorTests.CreateJpeg(300, 200));

        string html = await client.GetStringAsync($"/workshops/details/{id}");
        string url = Regex.Match(html, @"/images/[0-9a-f]{32}\.webp").Value;
        HttpResponseMessage image = await client.GetAsync(url);
        Assert.Equal("image/webp", image.Content.Headers.ContentType?.MediaType);
        Assert.True(image.Headers.CacheControl?.MaxAge > TimeSpan.FromDays(300));
    }

    [Fact]
    public async Task Upload_Html_IsRejected()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        HttpClient client = await factory.CreateStaffClientAsync();

        HttpResponseMessage response =
            await UploadAsync(client, id, "<script>alert(1)</script>"u8.ToArray());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Ez nem kép", await WorkshopWebFactory.ReadTextAsync(response));
    }

    [Theory]
    [InlineData("/images/..%2f..%2fappsettings.json")]
    [InlineData("/images/appsettings.json")]
    [InlineData("/images/00000000000000000000000000000000.webp")]
    public async Task Image_UnknownName_IsNotFound(string url)
    {
        HttpResponseMessage response =
            await factory.CreateAnonymousClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Null(response.Headers.CacheControl?.MaxAge);
    }

    [Fact]
    public async Task Export_IsUtf8CsvWithBom()
    {
        HttpClient client = await factory.CreateStaffClientAsync();

        HttpResponseMessage response =
            await client.GetAsync("/admin/bookings/export?year=2026");

        byte[] content = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal("text/csv", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(Encoding.UTF8.GetPreamble(), content[..3]);
        Assert.StartsWith("Mikor;Ki;Mire;Fő", Encoding.UTF8.GetString(content[3..]));
    }

    private static async Task<HttpResponseMessage> UploadAsync(
        HttpClient client, int id, byte[] content)
    {
        string url = $"/admin/images/edit/{id}";
        string html = await client.GetStringAsync(url);
        Match token = Regex.Match(html,
            @"name=""__RequestVerificationToken"" type=""hidden"" value=""([^""]+)""");
        ByteArrayContent file = new(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        MultipartFormDataContent form = new()
        {
            { new StringContent(token.Groups[1].Value), "__RequestVerificationToken" },
            { file, "file", "kep.jpg" }
        };
        return await client.PostAsync(url, form);
    }
}
