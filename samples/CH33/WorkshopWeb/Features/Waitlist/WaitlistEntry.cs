using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkshopWeb.Models;

namespace WorkshopWeb.Features.Waitlist;

// 32.3: a várólista egy sora, a táblája leírásával együtt.
// Aki egy betelt foglalkozásnál szólást kért.
public class WaitlistEntry
{
    public int Id { get; set; }

    public int WorkshopId { get; set; }
    public Workshop Workshop { get; set; } = null!;

    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    // null, amíg nem szóltunk neki.
    public DateTime? NotifiedAt { get; set; }
}

// Így az ApplicationDbContextnek nem kell tudnia erről a mappáról.
public class WaitlistEntryConfiguration : IEntityTypeConfiguration<WaitlistEntry>
{
    public void Configure(EntityTypeBuilder<WaitlistEntry> builder)
    {
        builder.ToTable("WaitlistEntries");
        builder.HasIndex(e => new { e.WorkshopId, e.UserId }).IsUnique();
    }
}
