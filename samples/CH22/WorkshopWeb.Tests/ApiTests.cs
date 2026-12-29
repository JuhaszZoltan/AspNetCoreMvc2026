using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Dtos;
using WorkshopWeb.Repositories;

namespace WorkshopWeb.Tests;

// 14.5: az API tesztje: státuszkódok, hibaalak, jogosultság.
public class ApiTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    private const string Url = "/api/workshops";

    [Fact]
    public async Task GetPage_FindsByTitle()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        HttpClient client = factory.CreateAnonymousClient();
        WorkshopDto workshop = await GetAsync(client, id);

        WorkshopPage? page = await client.GetFromJsonAsync<WorkshopPage>(
            $"{Url}?search={workshop.Title}");

        Assert.Equal(id, Assert.Single(page!.Items).Id);
        Assert.Equal(5, page.Items[0].FreeSeats);
    }

    [Fact]
    public async Task GetOne_Unknown_ReturnsProblemJson()
    {
        HttpResponseMessage response =
            await factory.CreateAnonymousClient().GetAsync($"{Url}/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json",
            response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Post_Anonymous_Returns401()
    {
        HttpResponseMessage response = await factory.CreateAnonymousClient()
            .PostAsJsonAsync(Url, CreateBody());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_Visitor_Returns403()
    {
        HttpClient client = await factory.CreateVisitorClientAsync();

        HttpResponseMessage response = await client.PostAsJsonAsync(Url, CreateBody());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Post_WithoutToken_Returns400()
    {
        HttpClient client = await factory.CreateStaffClientAsync();

        HttpResponseMessage response = await client.PostAsJsonAsync(Url, CreateBody());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_Valid_ReturnsCreated()
    {
        HttpClient client = await CreateStaffApiClientAsync();

        HttpResponseMessage response = await client.PostAsJsonAsync(Url, CreateBody());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        WorkshopDto? created = await client.GetFromJsonAsync<WorkshopDto>(
            response.Headers.Location);
        Assert.Equal("Gyertyaöntés", created!.Title);
        Assert.Equal(1.5m, created.DurationHours);
    }

    [Fact]
    public async Task Post_TooExpensive_NamesTheField()
    {
        HttpClient client = await CreateStaffApiClientAsync();

        HttpResponseMessage response =
            await client.PostAsJsonAsync(Url, CreateBody(price: 200_000));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        ValidationProblemDetails? problem =
            await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(["Price"], problem!.Errors.Keys);
    }

    [Fact]
    public async Task Put_OldVersion_Returns409()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        HttpClient client = await CreateStaffApiClientAsync();
        WorkshopDto original = await GetAsync(client, id);

        HttpResponseMessage first = await client.PutAsJsonAsync(
            $"{Url}/{id}", original with { Price = 2000 });
        HttpResponseMessage second = await client.PutAsJsonAsync(
            $"{Url}/{id}", original with { Price = 3000 });

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        Assert.Equal(2000, (await GetAsync(client, id)).Price);
    }

    private static async Task<WorkshopDto> GetAsync(HttpClient client, int id)
    {
        return (await client.GetFromJsonAsync<WorkshopDto>($"{Url}/{id}"))!;
    }

    // Munkatárs, aki a tokent is minden kéréssel elküldi, mint az oldal szkriptje.
    private async Task<HttpClient> CreateStaffApiClientAsync()
    {
        HttpClient client = await factory.CreateStaffClientAsync();
        string html = await client.GetStringAsync("/admin/workshops");
        Match token = Regex.Match(html,
            @"name=""__RequestVerificationToken"" type=""hidden"" value=""([^""]+)""");
        client.DefaultRequestHeaders.Add(
            "RequestVerificationToken", token.Groups[1].Value);
        return client;
    }

    private static object CreateBody(int price = 4000)
    {
        return new
        {
            Title = "Gyertyaöntés",
            Description = "Illatos gyertyák",
            CategoryId = 1,
            StartsAt = DateTime.Today.AddDays(30).AddHours(10),
            DurationHours = 1.5,
            Capacity = 12,
            Price = price
        };
    }
}
