using Microsoft.AspNetCore.SignalR;
using WorkshopWeb.Queries;

namespace WorkshopWeb.Live;

// 22.1: a szabad helyek hubja; foglalkozásonként egy csoport.
// Amit a szerver hív a böngészőben.
public interface ISeatsClient
{
    Task SeatsChanged(int freeSeats);
}

// Amit a böngésző hív a szerveren. Bárki csatlakozhat, belépés nélkül is.
public class SeatsHub(BookingQueries queries) : Hub<ISeatsClient>
{
    public static string GroupOf(int workshopId) => $"workshop-{workshopId}";

    // Feliratkozik, és megmondja a mostani állást. null, ha nincs ilyen foglalkozás.
    public async Task<int?> Watch(int workshopId)
    {
        // Előbb a feliratkozás, aztán az olvasás: így a kettő közötti
        // változás sem vész el.
        await Groups.AddToGroupAsync(Context.ConnectionId, GroupOf(workshopId));
        return await queries.CountFreeSeatsAsync(workshopId);
    }
}
