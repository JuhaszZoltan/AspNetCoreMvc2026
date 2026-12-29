using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 33.1: egy üzenet.
[Index(nameof(SenderId), nameof(ClientId), nameof(ConversationId), IsUnique = true)]
public class ChatMessage
{
    public const int MaxLength = 2000;

    public int Id { get; set; }

    public int ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    public string SenderId { get; set; } = "";
    public AppUser Sender { get; set; } = null!;

    [MaxLength(MaxLength)]
    public string Text { get; set; } = "";

    public DateTime SentAt { get; set; }

    // 33.3: a böngésző adja. Az újraküldött üzenetet erről ismerjük fel.
    public Guid ClientId { get; set; }
}
