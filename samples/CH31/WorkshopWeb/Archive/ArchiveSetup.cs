namespace WorkshopWeb.Archive;

// 28.2: az archívum szolgáltatásai.
public static class ArchiveSetup
{
    public static IServiceCollection AddArchive(this IServiceCollection services)
    {
        services.AddOptions<ArchiveOptions>()
            .BindConfiguration("Archive")
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddScoped<ArchiveService>();
        services.AddHostedService<ArchiveWorker>();
        return services;
    }
}
