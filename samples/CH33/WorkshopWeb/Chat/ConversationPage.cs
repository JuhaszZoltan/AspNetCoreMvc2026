namespace WorkshopWeb.Chat;

// 33.2: egy beszélgetés oldala.
public class ConversationPage
{
    public int Id { get; set; }
    public string PartnerName { get; set; } = "";
    public List<MessageRow> Messages { get; set; } = [];

    // Van-e régebbi a legelső fölött?
    public bool HasOlder { get; set; }

    // true, ha nem a beszélgetés végét nézzük, hanem egy régebbi részét.
    public bool IsOlderPart { get; set; }

    // 33.4: meddig olvasta el a másik fél?
    public int PartnerReadId { get; set; }

    // 33.5: én tiltottam-e le őt?
    public bool IsBlockedByMe { get; set; }

    // Az űrlap. Hiba után a beírt szöveggel együtt kerül vissza.
    public MessageForm Form { get; set; } = new() { ClientId = Guid.NewGuid() };
}
