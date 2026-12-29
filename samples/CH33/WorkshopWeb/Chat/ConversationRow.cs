namespace WorkshopWeb.Chat;

// 33.2: egy sor a beszélgetések listájában.
public class ConversationRow
{
    public int Id { get; set; }
    public string PartnerName { get; set; } = "";
    public string LastText { get; set; } = "";
    public DateTime LastMessageAt { get; set; }
    public bool IsUnread { get; set; }
}
