namespace WorkshopWeb.Models;

// 17.3: a visszavonható törlés.
// Törléskor a sor megmarad, csak a törlés ideje kerül bele.
public interface ISoftDelete
{
    DateTime? DeletedAt { get; set; }
}
