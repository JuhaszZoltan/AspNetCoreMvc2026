using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Models;

namespace WorkshopWeb.Data;

// 3.1: az adatbázis C#-ból nézve. Minden DbSet egy tábla; változtatás után új migráció kell.
public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Workshop> Workshops { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Booking> Bookings { get; set; }

    public DbSet<AuditEntry> AuditEntries { get; set; }

    public DbSet<OutboxMessage> OutboxMessages { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<CartItem> CartItems { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderItem> OrderItems { get; set; }

    public DbSet<Payment> Payments { get; set; }

    public DbSet<PickupPoint> PickupPoints { get; set; }

    public DbSet<ArchiveEntry> ArchiveEntries { get; set; }

    public DbSet<Tag> Tags { get; set; }

    public DbSet<Supplier> Suppliers { get; set; }

    public DbSet<Material> Materials { get; set; }

    public DbSet<Purchase> Purchases { get; set; }

    public DbSet<PurchaseItem> PurchaseItems { get; set; }

    public DbSet<PurchaseEvent> PurchaseEvents { get; set; }

    public DbSet<PriceImport> PriceImports { get; set; }

    public DbSet<GroupRequest> GroupRequests { get; set; }

    public DbSet<ForumBoard> ForumBoards { get; set; }

    public DbSet<ForumTopic> ForumTopics { get; set; }

    public DbSet<ForumPost> ForumPosts { get; set; }

    public DbSet<ForumRead> ForumReads { get; set; }

    public DbSet<ForumReport> ForumReports { get; set; }

    // 33.1: üzenetváltás
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<ConversationMember> ConversationMembers { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }
    public DbSet<UserBlock> UserBlocks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 9.1: az Identity táblái ebben készülnek, nem maradhat el.
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole
        {
            Id = RoleNames.StaffId,
            Name = RoleNames.Staff,
            NormalizedName = "STAFF",
            ConcurrencyStamp = "staff"
        });

        // 3.4: a HasData a migráció része, ezért kell hozzá rögzített azonosító.
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Kerámia", EnglishName = "Pottery" },
            new Category { Id = 2, Name = "Textil", EnglishName = "Textiles" },
            new Category { Id = 3, Name = "Fa", EnglishName = "Woodwork" },
            new Category { Id = 4, Name = "Papír", EnglishName = "Paper" },
            new Category { Id = 5, Name = "Üveg", EnglishName = "Glass" });

        modelBuilder.Entity<Tag>().HasData(
            new Tag { Id = 1, Name = "Ajándéknak" },
            new Tag { Id = 2, Name = "Gyerekeknek" },
            new Tag { Id = 3, Name = "Kezdőknek" },
            new Tag { Id = 4, Name = "Természetes anyag" });

        // Amíg van foglalkozás a kategóriában, a kategória nem törölhető.
        modelBuilder.Entity<Workshop>()
            // 3.4: a Restrict miatt az adatbázis visszautasítja a törlést, nem viszi magával a
            // foglalkozásokat.
            .HasOne(w => w.Category)
            .WithMany(c => c.Workshops)
            .OnDelete(DeleteBehavior.Restrict);

        // Amíg van rá jelentkező, a foglalkozás sem törölhető.
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Workshop)
            .WithMany(w => w.Bookings)
            .OnDelete(DeleteBehavior.Restrict);

        // A legújabb jelentkezések listájához. Az Include oszlopai miatt
        // az index önmagában elég, a táblát nem kell megnyitni.
        modelBuilder.Entity<Booking>()
            .HasIndex(b => b.CreatedAt)
            .IncludeProperties(b => new { b.WorkshopId, b.UserId, b.Seats });

        // Csak a várakozó levelek vannak benne, ezért mindig kicsi marad.
        modelBuilder.Entity<OutboxMessage>()
            .HasIndex(m => m.NextAttemptAt)
            .HasFilter("[SentAt] IS NULL");

        // Minden lekérdezésbe bekerül, amíg valaki név szerint ki nem kapcsolja.
        modelBuilder.Entity<Workshop>()
            .HasQueryFilter(QueryFilters.SoftDelete, w => w.DeletedAt == null);
        modelBuilder.Entity<Product>()
            .HasQueryFilter(QueryFilters.SoftDelete, p => p.DeletedAt == null)
            // Az SQL Server minden régi állapotot megőriz egy másik táblában.
            .ToTable("Products", table => table.IsTemporal());

        // A rendelés a vevőt és a terméket is megtartja.
        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Product)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        // Egy rendelésnek egyszerre legfeljebb egy nyitott fizetése lehet.
        modelBuilder.Entity<Payment>()
            .HasIndex(p => p.OrderId)
            .IsUnique()
            .HasFilter("[State] = 0");
        modelBuilder.Entity<Payment>()
            .HasIndex(p => p.ProviderId)
            .IsUnique();

        // Egy felhasználónak egyszerre egy félbehagyott kérése lehet.
        modelBuilder.Entity<GroupRequest>()
            .HasIndex(r => r.UserId)
            .IsUnique()
            .HasFilter("[SubmittedAt] IS NULL");
        // Törölt kategóriánál az első lépés újra üres lesz.
        modelBuilder.Entity<GroupRequest>()
            .HasOne(r => r.Category)
            .WithMany()
            .OnDelete(DeleteBehavior.SetNull);

        // A rendelés a beszállítót, a felvevőjét és az anyagait is megtartja.
        modelBuilder.Entity<Purchase>()
            .HasOne(p => p.Supplier)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Purchase>()
            .HasOne(p => p.CreatedBy)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Purchase>()
            .HasOne(p => p.SubmittedBy)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PurchaseItem>()
            .HasOne(i => i.Material)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PurchaseEvent>()
            .HasOne(e => e.User)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        // A feltöltött sorokat mindig egyben olvassuk és írjuk.
        modelBuilder.Entity<PriceImport>()
            .ComplexCollection(i => i.Rows, rows => rows.ToJson());

        ConfigureForum(modelBuilder);
        ConfigureChat(modelBuilder);

        // A Features mappa táblái a saját mappájukban írják le magukat.
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }

    // 33.1: az üzenetek táblái. A felhasználó törlése egyiket sem viheti magával.
    private static void ConfigureChat(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConversationMember>()
            .HasOne(m => m.User)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ChatMessage>()
            .HasOne(m => m.Sender)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<UserBlock>()
            .HasOne(b => b.Blocker)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<UserBlock>()
            .HasOne(b => b.Blocked)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }

    // 32.1: a fórum táblái.
    private static void ConfigureForum(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ForumBoard>().HasData(
            new ForumBoard
            {
                Id = 1, Name = "Kérdések a foglalkozásokról",
                Description = "Mit hozz, mire számíts, melyikkel érdemes kezdeni?"
            },
            new ForumBoard
            {
                Id = 2, Name = "Otthoni műhely",
                Description = "Anyagok, szerszámok, elrontott és megmentett darabok."
            },
            new ForumBoard
            {
                Id = 3, Name = "Elkészült!",
                Description = "Mutasd meg, mire vagy büszke."
            });

        // Két felhasználónak nem lehet ugyanaz a beceneve.
        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Nickname)
            .IsUnique();

        modelBuilder.Entity<ForumTopic>()
            .HasQueryFilter(QueryFilters.SoftDelete, t => t.DeletedAt == null);
        // Ami a témához tartozik, az vele együtt tűnik el.
        modelBuilder.Entity<ForumPost>()
            .HasQueryFilter(QueryFilters.SoftDelete, p => p.Topic.DeletedAt == null);
        modelBuilder.Entity<ForumRead>()
            .HasQueryFilter(QueryFilters.SoftDelete, r => r.Topic.DeletedAt == null);
        modelBuilder.Entity<ForumReport>()
            .HasQueryFilter(QueryFilters.SoftDelete, r => r.Post.Topic.DeletedAt == null);
        // A lista sorrendje: kitűzöttek elöl, utána a legfrissebb.
        modelBuilder.Entity<ForumTopic>()
            .HasIndex(t => new { t.BoardId, t.IsPinned, t.LastPostAt })
            .IsDescending(false, true, true);

        // Egy felhasználó törlése ne vigye magával mások beszélgetését.
        modelBuilder.Entity<ForumTopic>()
            .HasOne(t => t.Author)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ForumPost>()
            .HasOne(p => p.Author)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ForumReport>()
            .HasOne(r => r.Reporter)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        // Az utolsó hozzászólás kereséséhez: ki mikor írt utoljára?
        modelBuilder.Entity<ForumPost>()
            .HasIndex(p => new { p.AuthorId, p.CreatedAt });
    }
}
