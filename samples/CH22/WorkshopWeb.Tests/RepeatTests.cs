using System.Net;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 16.4: az átnézésen elfogadott „Ismétlés” funkció tesztjei.
public class RepeatTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Theory]
    [InlineData(10, 17)]
    [InlineData(-10, 4)]
    public async Task Repeat_CreatesNextFutureOccasion(int daysFromNow, int expectedDays)
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5, daysFromNow);
        HttpClient client = await factory.CreateStaffClientAsync();

        HttpResponseMessage response = await RepeatAsync(client, id);

        Workshop original = await FindAsync(id);
        Workshop copy = await FindAsync(GetId(response));
        Assert.NotEqual(id, copy.Id);
        Assert.Equal(original.StartsAt.AddDays(expectedDays - daysFromNow), copy.StartsAt);
        Assert.Equal(original.Title, copy.Title);
        Assert.True(copy.IsForBeginners);
    }

    [Fact]
    public async Task Repeat_Twice_CreatesOnlyOne()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        HttpClient client = await factory.CreateStaffClientAsync();

        HttpResponseMessage first = await RepeatAsync(client, id);
        HttpResponseMessage second = await RepeatAsync(client, id);

        Assert.NotEqual(id, GetId(first));
        Assert.Equal(id, GetId(second));
    }

    [Fact]
    public async Task Repeat_UnknownWorkshop_IsNotFound()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        HttpClient client = await factory.CreateStaffClientAsync();

        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            client, $"/workshops/details/{id}", "/workshops/repeat/999999", []);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Repeat_Visitor_IsDenied()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        HttpClient client = await factory.CreateVisitorClientAsync();

        HttpResponseMessage response = await RepeatAsync(client, id);

        Assert.StartsWith("/account/denied",
            response.Headers.Location!.PathAndQuery);
    }

    [Fact]
    public async Task Repeat_WithGet_IsNotFound()
    {
        HttpClient client = await factory.CreateStaffClientAsync();

        HttpResponseMessage response = await client.GetAsync("/workshops/repeat/1");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task<HttpResponseMessage> RepeatAsync(HttpClient client, int id)
    {
        return await WorkshopWebFactory.PostFormAsync(client,
            $"/workshops/details/{id}", $"/workshops/repeat/{id}", []);
    }

    // /workshops/details/12 → 12
    private static int GetId(HttpResponseMessage response)
    {
        return int.Parse(response.Headers.Location!.OriginalString.Split('/').Last());
    }

    private async Task<Workshop> FindAsync(int id)
    {
        using ApplicationDbContext context = factory.Database.CreateContext();
        return (await context.Workshops.FindAsync(id))!;
    }
}
