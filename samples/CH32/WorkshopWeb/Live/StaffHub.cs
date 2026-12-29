using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using WorkshopWeb.Models;
using WorkshopWeb.Queries;

namespace WorkshopWeb.Live;

// 22.4: értesítés a munkatársaknak.
public interface IStaffClient
{
    Task BookingArrived(BookingNotice notice);
}

// Név van az üzenetben, ezért csak munkatárs csatlakozhat.
[Authorize(Roles = RoleNames.Staff)]
public class StaffHub : Hub<IStaffClient>
{
}
