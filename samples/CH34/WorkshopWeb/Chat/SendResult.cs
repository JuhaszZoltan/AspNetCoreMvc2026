namespace WorkshopWeb.Chat;

// 33.2: a küldés eredménye. Ha a Message és az Error is null, nincs ilyen beszélgetés.
public record SendResult(MessageRow? Message, string? Error = null);
