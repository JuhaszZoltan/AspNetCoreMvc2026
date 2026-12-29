using System.Net;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using WorkshopWeb.Queries;
using WorkshopWeb.Services;

namespace WorkshopWeb.Tests;

// 22.: valódi SignalR-kliens csatlakozik a memóriában futó alkalmazáshoz.
public class LiveTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    private static readonly TimeSpan patience = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task Book_SendsFreeSeats_ToWatchersOfThatWorkshop()
    {
        int watched = await factory.Database.AddWorkshopAsync(capacity: 5);
        int other = await factory.Database.AddWorkshopAsync(capacity: 5);
        await using HubConnection connection = Connect("/hubs/seats");
        TaskCompletionSource<int> received = new();
        connection.On<int>("SeatsChanged", seats => received.TrySetResult(seats));
        await connection.StartAsync();
        Assert.Equal(5, await connection.InvokeAsync<int?>("Watch", watched));

        // A másiké érkezne előbb, ha rossz csoportba menne.
        await BookAsync(other, seats: 1);
        await BookAsync(watched, seats: 2);

        Assert.Equal(3, await received.Task.WaitAsync(patience));
    }

    [Fact]
    public async Task Watch_UnknownWorkshop_ReturnsNull()
    {
        await using HubConnection connection = Connect("/hubs/seats");
        await connection.StartAsync();

        Assert.Null(await connection.InvokeAsync<int?>("Watch", 999_999));
    }

    [Fact]
    public async Task StaffHub_Anonymous_IsRefused()
    {
        await using HubConnection connection = Connect("/hubs/staff");

        HttpRequestException exception =
            await Assert.ThrowsAsync<HttpRequestException>(() => connection.StartAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, exception.StatusCode);
    }

    [Fact]
    public async Task StaffHub_Staff_GetsNotice()
    {
        int workshopId = await factory.Database.AddWorkshopAsync(capacity: 5);
        string cookie = await factory.GetStaffCookieAsync();
        await using HubConnection connection = Connect("/hubs/staff", cookie);
        TaskCompletionSource<BookingNotice> received = new();
        connection.On<BookingNotice>("BookingArrived", received.SetResult);
        await connection.StartAsync();

        await BookAsync(workshopId, seats: 2);

        BookingNotice notice = await received.Task.WaitAsync(patience);
        Assert.Equal((workshopId, "Teszt Elek", 2),
            (notice.WorkshopId, notice.FullName, notice.Seats));
    }

    private HubConnection Connect(string url, string? cookie = null)
    {
        return new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, url), options =>
            {
                // A tesztszervernek nincs portja: a kérések memóriában mennek.
                options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
                options.Transports = HttpTransportType.LongPolling;
                if (cookie is not null)
                {
                    options.Headers["Cookie"] = cookie;
                }
            })
            .Build();
    }

    private async Task BookAsync(int workshopId, int seats)
    {
        await using AsyncServiceScope scope = factory.Services.CreateAsyncScope();
        BookingResult result = await scope.ServiceProvider
            .GetRequiredService<BookingService>()
            .BookAsync(workshopId, await factory.Database.AddUserAsync(), seats);
        Assert.Equal(BookingResult.Success, result);
    }
}
