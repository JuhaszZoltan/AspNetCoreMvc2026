using WorkshopWeb.Chat;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 33.6: megjegyzi, mit küldtek volna ki.
public class FakeChatUpdates : IChatUpdates
{
    public List<string> Calls { get; } = [];

    public Task MessageArrivedAsync(ChatMessage message, string partnerId)
    {
        Calls.Add($"üzenet: {message.Text}");
        return Task.CompletedTask;
    }

    public Task ReadAsync(int conversationId, int messageId, string readerId, string partnerId)
    {
        Calls.Add($"olvasta: {messageId}");
        return Task.CompletedTask;
    }
}
