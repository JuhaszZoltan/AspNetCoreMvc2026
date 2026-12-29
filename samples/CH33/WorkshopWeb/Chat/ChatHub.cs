using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace WorkshopWeb.Chat;

// 33.3: amit a szerver hív a böngészőben.
public interface IChatClient
{
    Task MessageArrived(int conversationId, MessageRow message);
    Task PartnerRead(int conversationId, int messageId);
    Task PartnerTyping(int conversationId);

    // Változott, hány olvasatlan beszélgetés van; a számot az oldal kéri le.
    Task UnreadChanged();
}

// Üzenetet nem ezen küldünk, hanem HTTP-n. A böngésző egyetlen dolgot hív: „gépelek”.
[Authorize]
public class ChatHub(ChatService chatService) : Hub<IChatClient>
{
    private static readonly TimeSpan typingPause = TimeSpan.FromSeconds(2);

    // 33.5: bárki bármilyen számmal hívhatja, ezért itt is meg kell nézni, tagja-e.
    public async Task Typing(int conversationId)
    {
        DateTime now = DateTime.UtcNow;
        if (Context.Items["typedAt"] is DateTime typedAt && now - typedAt < typingPause)
        {
            return;
        }
        Context.Items["typedAt"] = now;
        string? partnerId = await chatService.FindTypingTargetAsync(
            conversationId, Context.UserIdentifier!);
        if (partnerId is not null)
        {
            await Clients.User(partnerId).PartnerTyping(conversationId);
        }
    }
}
