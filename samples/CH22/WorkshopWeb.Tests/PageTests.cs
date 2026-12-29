using System.Net;

namespace WorkshopWeb.Tests;

// 11.3: az egész alkalmazás elindul a memóriában, a teszt böngészőként kérdezi.
public class PageTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Theory]
    [InlineData("/")]
    [InlineData("/workshops")]
    [InlineData("/workshops?search=nincs+ilyen&pageNumber=99")]
    [InlineData("/workshops/calendar/2027/1")]
    [InlineData("/categories")]
    [InlineData("/account/login")]
    public async Task PublicPage_ReturnsOk(string url)
    {
        HttpResponseMessage response =
            await factory.CreateAnonymousClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("/workshops/details/999999")]
    [InlineData("/workshops/calendar/0/1")]
    [InlineData("/workshops/calendar/2027/13")]
    public async Task UnknownPage_ReturnsNotFound(string url)
    {
        HttpResponseMessage response =
            await factory.CreateAnonymousClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Nincs ilyen oldal",
            await WorkshopWebFactory.ReadTextAsync(response));
    }

    [Theory]
    [InlineData("/workshops/create")]
    [InlineData("/bookings")]
    [InlineData("/admin/users")]
    public async Task ProtectedPage_Anonymous_RedirectsToLogin(string url)
    {
        HttpResponseMessage response =
            await factory.CreateAnonymousClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("/account/login",
            response.Headers.Location!.PathAndQuery);
    }

    [Theory]
    [InlineData("/workshops/create")]
    [InlineData("/admin/users")]
    public async Task StaffPage_Visitor_IsDenied(string url)
    {
        HttpClient client = await factory.CreateVisitorClientAsync();

        HttpResponseMessage response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("/account/denied",
            response.Headers.Location!.PathAndQuery);
    }

    [Fact]
    public async Task PostWithoutToken_IsRejected()
    {
        HttpClient client = await factory.CreateStaffClientAsync();

        HttpResponseMessage response = await client.PostAsync(
            "/workshops/create", new FormUrlEncodedContent([]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ValidForm_AppearsOnDetailsPage()
    {
        HttpClient client = await factory.CreateStaffClientAsync();

        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            client, "/workshops/create", "/workshops/create", CreateFields());

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        string html = await WorkshopWebFactory.ReadTextAsync(
            await client.GetAsync(response.Headers.Location));
        Assert.Contains("A foglalkozás felkerült a listára.", html);
        Assert.Contains("Gyertyaöntés", html);
        Assert.Matches(@"id=""freeSeats""[^>]*>12<", html);
    }

    [Fact]
    public async Task Create_WithoutTitle_ShowsFormAgain()
    {
        HttpClient client = await factory.CreateStaffClientAsync();
        Dictionary<string, string> fields = CreateFields();
        fields["Title"] = "";

        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            client, "/workshops/create", "/workshops/create", fields);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        string html = await WorkshopWebFactory.ReadTextAsync(response);
        Assert.Contains("A cím megadása kötelező.", html);
        Assert.Contains("Illatos gyertyák", html);
    }

    [Fact]
    public async Task Book_Visitor_SeesBookingInList()
    {
        int workshopId = await factory.Database.AddWorkshopAsync(capacity: 5);
        HttpClient client = await factory.CreateVisitorClientAsync();

        await WorkshopWebFactory.PostFormAsync(client,
            $"/workshops/details/{workshopId}", $"/bookings/create/{workshopId}",
            new() { ["seats"] = "2" });

        string html = await WorkshopWebFactory.ReadTextAsync(
            await client.GetAsync("/bookings"));
        Assert.Contains("Sikerült, várunk!", html);
        Assert.Contains($"/workshops/details/{workshopId}", html);
    }

    // Úgy, ahogy a böngésző küldi: minden érték szöveg.
    private static Dictionary<string, string> CreateFields()
    {
        return new()
        {
            ["Title"] = "Gyertyaöntés",
            ["Description"] = "Illatos gyertyák",
            ["CategoryId"] = "1",
            ["StartsAt"] = $"{DateTime.Today.AddDays(30):yyyy-MM-dd}T10:00",
            ["DurationHours"] = "1,5",
            ["Capacity"] = "12",
            ["Price"] = "4000"
        };
    }
}
