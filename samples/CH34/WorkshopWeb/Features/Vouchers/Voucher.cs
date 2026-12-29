using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Features.Vouchers;

// 34.4: az utalvány és a régi adatbázis olvasása.
// A régi tábla, a mi neveinkkel. A régi nevek ebben a fájlban maradnak.
[Table("Utalvany")]
public class Voucher
{
    public int Id { get; set; }

    [Column("Kod"), MaxLength(20), Unicode(false)]
    public string Code { get; set; } = "";

    [Column("Tipus", TypeName = "char(1)")]
    public string Kind { get; set; } = "";

    [Column("Osszeg")]
    public int Amount { get; set; }

    [Column("Felhasznalt")]
    public int Spent { get; set; }

    [Column("Kiallitva", TypeName = "datetime")]
    public DateTime IssuedAt { get; set; }
}

// Külön adatbázis, külön context. Migráció nincs hozzá: a táblák a régi rendszeréi.
public class LegacyContext(DbContextOptions<LegacyContext> options) : DbContext(options)
{
    public DbSet<Voucher> Vouchers { get; set; }
}
