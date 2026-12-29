namespace WorkshopWeb.Queries;

// 17.4: a módosítások listájának egy sora.
public record HistoryRow(DateTime ChangedAt, string UserName,
    string PropertyName, string? OldValue, string? NewValue);
