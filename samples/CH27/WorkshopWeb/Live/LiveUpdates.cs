using Microsoft.AspNetCore.SignalR;
using WorkshopWeb.Queries;
using WorkshopWeb.Services;

namespace WorkshopWeb.Live;

// 22.3: mentés után szól a nyitott oldalaknak.
public class LiveUpdates(
    BookingQueries queries,
    IHubContext<SeatsHub, ISeatsClient> seatsHub,
    IHubContext<StaffHub, IStaffClient> staffHub,
    ILogger<LiveUpdates> logger) : ILiveUpdates
{
    // Mindig a teljes számot küldjük, nem a különbséget: egy elveszett
    // vagy kétszer megjött üzenet így nem rontja el a többit.
    public async Task SeatsChangedAsync(int workshopId)
    {
        await TryAsync(async () =>
        {
            if (await queries.CountFreeSeatsAsync(workshopId) is int freeSeats)
            {
                await seatsHub.Clients.Group(SeatsHub.GroupOf(workshopId))
                    .SeatsChanged(freeSeats);
            }
        });
    }

    public async Task BookingArrivedAsync(int workshopId, string userId)
    {
        await TryAsync(async () =>
        {
            if (await queries.FindNoticeAsync(workshopId, userId) is BookingNotice notice)
            {
                await staffHub.Clients.All.BookingArrived(notice);
            }
        });
    }

    // A jelentkezés már megvan: ha az értesítés vagy a hozzá való
    // lekérdezés nem sikerül, attól még ne legyen hibaoldal.
    private async Task TryAsync(Func<Task> send)
    {
        try
        {
            await send();
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Az élő értesítés nem ment ki");
        }
    }
}
