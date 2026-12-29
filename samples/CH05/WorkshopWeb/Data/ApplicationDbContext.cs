using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Models;

namespace WorkshopWeb.Data;

// 3.1: az adatbázis C#-ból nézve. Minden DbSet egy tábla; változtatás után új migráció kell.
public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Workshop> Workshops { get; set; }

    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 3.4: a HasData a migráció része, ezért kell hozzá rögzített azonosító.
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Kerámia" },
            new Category { Id = 2, Name = "Textil" },
            new Category { Id = 3, Name = "Fa" },
            new Category { Id = 4, Name = "Papír" },
            new Category { Id = 5, Name = "Üveg" });

        // Amíg van foglalkozás a kategóriában, a kategória nem törölhető.
        modelBuilder.Entity<Workshop>()
            // 3.4: a Restrict miatt az adatbázis visszautasítja a törlést, nem viszi magával a
            // foglalkozásokat.
            .HasOne(w => w.Category)
            .WithMany(c => c.Workshops)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
