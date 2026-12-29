namespace WorkshopWeb.Archive;

// 28.2: az archívum listájának sora.
// A lista egy sora. A JSON nincs benne, az sokkal nagyobb, és nem mutatjuk.
public record ArchiveRow(
    int Id, string EntityName, int EntityId, string Title, DateTime ArchivedAt);
