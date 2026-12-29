using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 33.5: ki kit tiltott le.
[PrimaryKey(nameof(BlockerId), nameof(BlockedId))]
public class UserBlock
{
    public string BlockerId { get; set; } = "";
    public AppUser Blocker { get; set; } = null!;

    public string BlockedId { get; set; } = "";
    public AppUser Blocked { get; set; } = null!;
}
