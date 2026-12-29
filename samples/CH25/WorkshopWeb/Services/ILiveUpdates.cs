namespace WorkshopWeb.Services;

// 22.3: a service csak ezt ismeri, a SignalR-t nem.
// A nyitott oldalak értesítése. Csak kényelem: ha elmarad,
// az oldal újratöltése akkor is a valódi állapotot mutatja.
public interface ILiveUpdates
{
    Task SeatsChangedAsync(int workshopId);
    Task BookingArrivedAsync(int workshopId, string userId);
}
