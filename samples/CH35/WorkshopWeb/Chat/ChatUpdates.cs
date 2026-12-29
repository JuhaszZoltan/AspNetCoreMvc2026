using Microsoft.AspNetCore.SignalR;
using WorkshopWeb.Models;

namespace WorkshopWeb.Chat;

// 33.3: a felhasználó minden nyitott lapja megkapja, bármelyik gépén.
public class ChatUpdates(
    IHubContext<ChatHub, IChatClient> hub, ILogger<ChatUpdates> logger) : IChatUpdates
{
    public async Task MessageArrivedAsync(ChatMessage message, string partnerId)
    {
        await TryAsync(async () =>
        {
            await hub.Clients.User(partnerId).MessageArrived(
                message.ConversationId, ChatQueries.ToRow(message, partnerId));
            // A feladónak is: lehet, hogy a telefonján is nyitva van.
            await hub.Clients.User(message.SenderId).MessageArrived(
                message.ConversationId, ChatQueries.ToRow(message, message.SenderId));
        });
    }

    public async Task ReadAsync(
        int conversationId, int messageId, string readerId, string partnerId)
    {
        await TryAsync(async () =>
        {
            await hub.Clients.User(partnerId).PartnerRead(conversationId, messageId);
            await hub.Clients.User(readerId).UnreadChanged();
        });
    }

    // Az üzenet már megvan az adatbázisban: ha az értesítés nem megy ki, az nem hiba.
    private async Task TryAsync(Func<Task> send)
    {
        try
        {
            await send();
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Az üzenet értesítése nem ment ki");
        }
    }
}
