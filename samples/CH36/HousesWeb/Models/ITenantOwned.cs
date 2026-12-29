namespace HousesWeb.Models;

// 35.4: jelölő felület a szűrőhöz.
// Ami egy házé, azt a többi nem láthatja.
public interface ITenantOwned
{
    int TenantId { get; set; }
}
