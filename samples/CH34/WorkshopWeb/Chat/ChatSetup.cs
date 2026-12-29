namespace WorkshopWeb.Chat;

// 33.: az üzenetváltás szolgáltatásai.
public static class ChatSetup
{
    public static IServiceCollection AddChat(this IServiceCollection services)
    {
        services.AddScoped<ChatQueries>();
        services.AddScoped<ChatService>();
        services.AddScoped<IChatUpdates, ChatUpdates>();
        return services;
    }
}
