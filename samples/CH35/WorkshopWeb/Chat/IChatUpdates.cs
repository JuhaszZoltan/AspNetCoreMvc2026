using WorkshopWeb.Models;

namespace WorkshopWeb.Chat;

// 33.3: a nyitott oldalak értesítése, a szolgáltatás szavaival (22.3).
public interface IChatUpdates
{
    Task MessageArrivedAsync(ChatMessage message, string partnerId);
    Task ReadAsync(int conversationId, int messageId, string readerId, string partnerId);
}
