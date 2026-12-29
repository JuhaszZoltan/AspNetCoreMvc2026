using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Chat;

// 33.2: olvasás. Minden metódus megkapja, ki kérdez, és csak a saját
// beszélgetéseiből válaszol: a munkatársnak sincs ide külön bejárata.
public class ChatQueries(ApplicationDbContext context)
{
    public const int PageSize = 50;

    public async Task<List<ConversationRow>> GetListAsync(string userId)
    {
        return await context.ConversationMembers
            // Amelyikben még senki nem írt, az nem jelenik meg.
            .Where(m => m.UserId == userId && m.Conversation.Messages.Any())
            .OrderByDescending(m => m.Conversation.LastMessageAt)
            .Take(PageSize)
            .Select(m => new ConversationRow
            {
                Id = m.ConversationId,
                PartnerName = m.Conversation.Members
                    .First(other => other.UserId != userId).User.Nickname!,
                LastText = m.Conversation.Messages
                    .OrderByDescending(message => message.Id).First().Text,
                LastMessageAt = m.Conversation.LastMessageAt,
                IsUnread = m.Conversation.Messages.Any(
                    message => message.Id > m.LastReadId && message.SenderId != userId)
            })
            .ToListAsync();
    }

    // null, ha nincs ilyen, vagy nem az övé. A kettő kívülről ne különbözzön.
    public async Task<ConversationPage?> GetPageAsync(int id, string userId, int? before)
    {
        ConversationPage? page = await context.ConversationMembers
            .Where(m => m.ConversationId == id && m.UserId == userId)
            .SelectMany(m => m.Conversation.Members.Where(other => other.UserId != userId))
            .Select(partner => new ConversationPage
            {
                Id = id,
                PartnerName = partner.User.Nickname!,
                PartnerReadId = partner.LastReadId,
                IsOlderPart = before != null,
                IsBlockedByMe = context.UserBlocks.Any(
                    b => b.BlockerId == userId && b.BlockedId == partner.UserId)
            })
            .FirstOrDefaultAsync();
        if (page is null)
        {
            return null;
        }
        // Eggyel többet kérünk: ebből derül ki, van-e még régebbi.
        page.Messages = await context.ChatMessages
            .Where(m => m.ConversationId == id && (before == null || m.Id < before))
            .OrderByDescending(m => m.Id)
            .Take(PageSize + 1)
            .Select(ToRow(userId))
            .ToListAsync();
        page.HasOlder = page.Messages.Count > PageSize;
        page.Messages = page.Messages.Take(PageSize).Reverse().ToList();
        return page;
    }

    // 33.3: ami a megadott üzenet után érkezett. Idegennek üres.
    public async Task<List<MessageRow>> GetAfterAsync(int id, string userId, int after)
    {
        return await context.ChatMessages
            .Where(m => m.ConversationId == id && m.Id > after
                && m.Conversation.Members.Any(member => member.UserId == userId))
            .OrderBy(m => m.Id)
            .Take(PageSize)
            .Select(ToRow(userId))
            .ToListAsync();
    }

    // 33.4: hány beszélgetésben van olvasatlan?
    public async Task<int> CountUnreadAsync(string userId)
    {
        return await context.ConversationMembers.CountAsync(m => m.UserId == userId
            && m.Conversation.Messages.Any(
                message => message.Id > m.LastReadId && message.SenderId != userId));
    }

    public static MessageRow ToRow(ChatMessage message, string userId)
    {
        return new MessageRow(message.Id, message.SenderId == userId, message.Text,
            message.SentAt.ToString("MM. dd. HH:mm"), message.ClientId);
    }

    private static Expression<Func<ChatMessage, MessageRow>> ToRow(string userId)
    {
        return message => ToRow(message, userId);
    }
}
