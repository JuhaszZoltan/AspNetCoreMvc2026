using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Chat;

// 33.2–33.5: írás. Mentés után szól a nyitott oldalaknak.
public class ChatService(
    ApplicationDbContext context, IChatUpdates updates, TimeProvider time)
{
    // Egy fórumos hozzászólás szerzőjének írunk. null, ha neki nem lehet.
    public async Task<int?> StartAsync(string userId, int postId)
    {
        string? partnerId = await context.ForumPosts
            .Where(p => p.Id == postId && p.AuthorId != userId)
            .Select(p => p.AuthorId)
            .FirstOrDefaultAsync();
        // Akinek nincs beceneve, annak a címzett nem tudná, kivel beszél.
        if (partnerId is null
            || !await context.Users.AnyAsync(u => u.Id == userId && u.Nickname != null))
        {
            return null;
        }
        string pairKey = Conversation.CreatePairKey(userId, partnerId);
        IQueryable<int?> existing = context.Conversations
            .Where(c => c.PairKey == pairKey)
            .Select(c => (int?)c.Id);
        if (await existing.FirstOrDefaultAsync() is int id)
        {
            return id;
        }
        Conversation conversation = new()
        {
            PairKey = pairKey,
            LastMessageAt = time.GetLocalNow().DateTime,
            Members =
            [
                new ConversationMember { UserId = userId },
                new ConversationMember { UserId = partnerId }
            ]
        };
        context.Conversations.Add(conversation);
        try
        {
            await context.SaveChangesAsync();
            return conversation.Id;
        }
        catch (DbUpdateException)
        {
            // Ugyanebben a pillanatban a másik fél is elkezdte.
            context.ChangeTracker.Clear();
            return await existing.FirstOrDefaultAsync();
        }
    }

    public async Task<SendResult> SendAsync(int conversationId, string userId, MessageForm form)
    {
        string? partnerId = await FindPartnerAsync(conversationId, userId);
        if (partnerId is null)
        {
            return new SendResult(null);
        }
        if (await IsBlockedAsync(userId, partnerId))
        {
            return new SendResult(null, "Ebben a beszélgetésben most nem lehet írni.");
        }
        ChatMessage message = await context.InTransactionAsync(async () =>
        {
            DateTime now = time.GetLocalNow().DateTime;
            // A beszélgetés sora innentől zárolva van: aki közben ugyanide ír, megvár.
            await context.Conversations
                .Where(c => c.Id == conversationId)
                .ExecuteUpdateAsync(set => set.SetProperty(c => c.LastMessageAt, now));
            // Lehet, hogy már megjött, csak a válaszunk veszett el útközben.
            ChatMessage? sent = await context.ChatMessages.FirstOrDefaultAsync(
                m => m.ConversationId == conversationId && m.SenderId == userId
                    && m.ClientId == form.ClientId);
            if (sent is not null)
            {
                return sent;
            }
            ChatMessage added = new()
            {
                ConversationId = conversationId, SenderId = userId, Text = form.Text!,
                SentAt = now, ClientId = form.ClientId!.Value
            };
            context.ChatMessages.Add(added);
            await context.SaveChangesAsync();
            return added;
        });
        // Csak a véglegesítés után (22.3).
        await updates.MessageArrivedAsync(message, partnerId);
        return new SendResult(ChatQueries.ToRow(message, userId));
    }

    // 33.4: eddig az üzenetig olvasta. Visszafelé nem lép, és csak létező üzenetig.
    public async Task MarkReadAsync(int conversationId, string userId, int messageId)
    {
        int updated = await context.ConversationMembers
            .Where(m => m.ConversationId == conversationId && m.UserId == userId
                && m.LastReadId < messageId
                && m.Conversation.Messages.Any(message => message.Id == messageId))
            .ExecuteUpdateAsync(set => set.SetProperty(m => m.LastReadId, messageId));
        if (updated > 0)
        {
            string partnerId = (await FindPartnerAsync(conversationId, userId))!;
            await updates.ReadAsync(conversationId, messageId, userId, partnerId);
        }
    }

    // 33.5: a letiltás mindkét irányban megállítja az üzeneteket.
    public async Task<bool> SetBlockedAsync(int conversationId, string userId, bool isBlocked)
    {
        string? partnerId = await FindPartnerAsync(conversationId, userId);
        if (partnerId is null)
        {
            return false;
        }
        IQueryable<UserBlock> block = context.UserBlocks
            .Where(b => b.BlockerId == userId && b.BlockedId == partnerId);
        if (!isBlocked)
        {
            await block.ExecuteDeleteAsync();
        }
        else if (!await block.AnyAsync())
        {
            context.UserBlocks.Add(new UserBlock { BlockerId = userId, BlockedId = partnerId });
            await context.SaveChangesAsync();
        }
        return true;
    }

    // 33.5: kinek szóljunk, hogy gépel? null, ha senkinek.
    public async Task<string?> FindTypingTargetAsync(int conversationId, string userId)
    {
        string? partnerId = await FindPartnerAsync(conversationId, userId);
        return partnerId is null || await IsBlockedAsync(userId, partnerId) ? null : partnerId;
    }

    // A beszélgetés másik tagja; null, ha a kérdező nem tagja.
    private async Task<string?> FindPartnerAsync(int conversationId, string userId)
    {
        return await context.ConversationMembers
            .Where(m => m.ConversationId == conversationId && m.UserId == userId)
            .SelectMany(m => m.Conversation.Members)
            .Where(m => m.UserId != userId)
            .Select(m => m.UserId)
            .FirstOrDefaultAsync();
    }

    private async Task<bool> IsBlockedAsync(string userId, string partnerId)
    {
        return await context.UserBlocks.AnyAsync(b =>
            (b.BlockerId == userId && b.BlockedId == partnerId)
            || (b.BlockerId == partnerId && b.BlockedId == userId));
    }
}
