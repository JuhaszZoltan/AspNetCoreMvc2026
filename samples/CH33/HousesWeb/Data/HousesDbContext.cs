using HousesWeb.Models;
using HousesWeb.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace HousesWeb.Data;

// 33.4: a szűrő minden ház tulajdonában lévő táblára rákerül.
public class HousesDbContext(DbContextOptions<HousesDbContext> options, CurrentTenant tenant)
    : DbContext(options)
{
    public const string TenantFilter = "Tenant";

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Workshop> Workshops { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<StaffMember> Staff { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>().HasIndex(t => t.Host).IsUnique();

        // Minden kérésnél a saját házát írja be, bár ez a metódus csak egyszer fut le.
        modelBuilder.Entity<Workshop>()
            .HasQueryFilter(TenantFilter, w => w.TenantId == tenant.Id);
        modelBuilder.Entity<Booking>()
            .HasQueryFilter(TenantFilter, b => b.TenantId == tenant.Id);
        modelBuilder.Entity<StaffMember>()
            .HasQueryFilter(TenantFilter, s => s.TenantId == tenant.Id);

        // Ami eddig egyedi volt, az most házon belül egyedi.
        modelBuilder.Entity<Workshop>().HasIndex(w => new { w.TenantId, w.Code }).IsUnique();
        modelBuilder.Entity<StaffMember>().HasIndex(s => new { s.TenantId, s.Email }).IsUnique();

        // A kulcs mindkét oszlop: a jelentkezés nem mutathat másik ház foglalkozására.
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Workshop)
            .WithMany(w => w.Bookings)
            .HasForeignKey(b => new { b.TenantId, b.WorkshopId })
            .HasPrincipalKey(w => new { w.TenantId, w.Id });
    }
}
