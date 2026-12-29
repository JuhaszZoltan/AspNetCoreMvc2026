using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 33.1: ki van benne a beszélgetésben, és meddig olvasta el.
[PrimaryKey(nameof(UserId), nameof(ConversationId))]
public class ConversationMember
{
    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;

    public int ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    public int LastReadId { get; set; }
}
