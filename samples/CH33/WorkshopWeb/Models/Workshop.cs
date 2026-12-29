using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 1.2: egy foglalkozás. A 3. fejezettől ez az osztály a tábla is; a MaxLength és a Precision az
// oszlop típusát adja.
public class Workshop : ISoftDelete, IAudited
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Title { get; set; } = "";

    [MaxLength(1000)]
    public string Description { get; set; } = "";

    // null, amíg nincs lefordítva.
    [MaxLength(100)]
    public string? EnglishTitle { get; set; }

    [MaxLength(1000)]
    public string? EnglishDescription { get; set; }

    public DateTime StartsAt { get; set; }

    [Precision(3, 1)]
    public decimal DurationHours { get; set; }

    public int Capacity { get; set; }
    public int Price { get; set; }
    public bool IsForBeginners { get; set; }

    public int CategoryId { get; set; }
    // 3.4: navigációs tulajdonság. Csak Include-dal vagy Selectben van benne adat.
    public Category Category { get; set; } = null!;

    // Aki tartja: a saját foglalkozását módosíthatja. null, ha még nincs meg.
    public string? InstructorId { get; set; }
    public AppUser? Instructor { get; set; }

    public List<Booking> Bookings { get; set; } = [];

    // A tárolt fájl neve. null, ha nincs kép.
    [MaxLength(50)]
    public string? ImageName { get; set; }

    public DateTime? DeletedAt { get; set; }

    // Az adatbázis minden módosításkor új értéket ad neki.
    [Timestamp]
    public byte[] Version { get; set; } = [];
}
