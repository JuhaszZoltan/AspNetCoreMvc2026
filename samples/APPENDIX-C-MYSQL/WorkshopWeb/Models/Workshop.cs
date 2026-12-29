using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 1.2: egy foglalkozás. A 3. fejezettől ez az osztály a tábla is; a MaxLength és a Precision az
// oszlop típusát adja.
public class Workshop
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Title { get; set; } = "";

    [MaxLength(1000)]
    public string Description { get; set; } = "";

    public DateTime StartsAt { get; set; }

    [Precision(3, 1)]
    public decimal DurationHours { get; set; }

    public int Capacity { get; set; }
    public int Price { get; set; }
    public bool IsForBeginners { get; set; }

    public int CategoryId { get; set; }
    // 3.4: navigációs tulajdonság. Csak Include-dal vagy Selectben van benne adat.
    public Category Category { get; set; } = null!;

    public List<Booking> Bookings { get; set; } = [];

    // Az adatbázis minden módosításkor új értéket ad neki.
    // C.1: a MySQL-ben nincs rowversion, a változatszámot mi léptetjük
    // (WorkshopService.UpdateAsync).
    [ConcurrencyCheck]
    public int Version { get; set; }
}
