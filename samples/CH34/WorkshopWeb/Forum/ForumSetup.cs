namespace WorkshopWeb.Forum;

// 32.: a fórum szolgáltatásai.
public static class ForumSetup
{
    public static IServiceCollection AddForum(this IServiceCollection services)
    {
        services.AddSingleton<ForumText>();
        services.AddScoped<ForumQueries>();
        services.AddScoped<ForumService>();
        services.AddScoped<ForumModeration>();
        return services;
    }
}
