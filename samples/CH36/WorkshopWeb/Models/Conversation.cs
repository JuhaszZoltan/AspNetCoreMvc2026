using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 33.1: két ember beszélgetése. Egy párnak egyetlen egy van.
[Index(nameof(PairKey), IsUnique = true)]
public class Conversation
{
    public int Id { get; set; }

    // A két azonosító, mindig ugyanabban a sorrendben.
    [MaxLength(80)]
    public string PairKey { get; set; } = "";

    // A lista sorrendjéhez; a szolgáltatás vezeti (32. fejezet eleje).
    public DateTime LastMessageAt { get; set; }

    public List<ConversationMember> Members { get; set; } = [];
    public List<ChatMessage> Messages { get; set; } = [];

    // Akárki kezdi, ugyanaz a kulcs lesz belőle.
    public static string CreatePairKey(string firstId, string secondId)
    {
        return string.CompareOrdinal(firstId, secondId) < 0
            ? $"{firstId}|{secondId}"
            : $"{secondId}|{firstId}";
    }
}
