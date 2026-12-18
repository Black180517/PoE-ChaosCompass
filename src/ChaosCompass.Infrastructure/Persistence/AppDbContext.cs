using ChaosCompass.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace ChaosCompass.Infrastructure.Persistence;

/// <summary>
/// EF-Core-Kontext für die lokale SQLite-Datenbank (ADR-03). Abbildung siehe docs/design/entwurf.md, Abschnitt 3.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>Erzeugt den Kontext.</summary>
    /// <param name="options">Konfiguration (Verbindungszeichenfolge).</param>
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>Strategien.</summary>
    public DbSet<Strategy> Strategies => Set<Strategy>();

    /// <summary>Item-Gruppen.</summary>
    public DbSet<ItemGroup> ItemGroups => Set<ItemGroup>();

    /// <summary>Marktsnapshots.</summary>
    public DbSet<MarketSnapshot> Snapshots => Set<MarketSnapshot>();

    /// <summary>Profit-Historie.</summary>
    public DbSet<ProfitHistoryEntry> ProfitHistory => Set<ProfitHistoryEntry>();

    /// <summary>Eigene Preise.</summary>
    public DbSet<ManualPrice> ManualPrices => Set<ManualPrice>();

    /// <summary>Bereits eingespielte einmalige Startdaten.</summary>
    public DbSet<SeedMarker> SeedMarkers => Set<SeedMarker>();

    /// <summary>Gruppenwert-Historie.</summary>
    public DbSet<GroupValueHistoryEntry> GroupValueHistory => Set<GroupValueHistoryEntry>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Strategy>(e =>
        {
            e.ToTable("Strategy");
            e.Property(s => s.Title).IsRequired().HasMaxLength(200);
            e.Property(s => s.League).IsRequired().HasMaxLength(100);
            e.Ignore(s => s.Costs);
            e.Ignore(s => s.Yields);
            e.HasMany(s => s.Positions).WithOne().HasForeignKey("StrategyId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StrategyPosition>(e =>
        {
            e.ToTable("StrategyPosition", t => t.HasCheckConstraint("CK_Quantity_NonNegative", "QuantityPerHour >= 0"));
            e.Property(p => p.ReferenceName).IsRequired();
            e.Ignore(p => p.DisplayKey);
        });

        modelBuilder.Entity<ItemGroup>(e =>
        {
            e.ToTable("ItemGroup");
            e.HasIndex(g => g.Name).IsUnique();
            e.HasMany(g => g.Weights).WithOne().HasForeignKey("ItemGroupId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<GroupWeight>().ToTable("GroupWeight");

        modelBuilder.Entity<MarketSnapshot>(e =>
        {
            e.ToTable("MarketSnapshot");
            e.HasIndex(s => s.TimestampUtc);
            e.HasMany(s => s.Prices).WithOne().HasForeignKey("SnapshotId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<MarketPrice>().ToTable("MarketPrice");

        modelBuilder.Entity<ManualPrice>(e =>
        {
            e.ToTable("ManualPrice");
            e.Property(p => p.ItemName).IsRequired().HasMaxLength(200);
            e.Property(p => p.Category).IsRequired().HasMaxLength(100);
            e.HasIndex(p => p.ItemName).IsUnique();
        });

        modelBuilder.Entity<SeedMarker>(e =>
        {
            e.ToTable("SeedMarker");
            e.HasKey(m => m.Name);
        });

        modelBuilder.Entity<ProfitHistoryEntry>(e =>
        {
            e.ToTable("ProfitHistory");
            e.HasOne<MarketSnapshot>().WithMany().HasForeignKey(p => p.SnapshotId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<Strategy>().WithMany().HasForeignKey(p => p.StrategyId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GroupValueHistoryEntry>(e =>
        {
            e.ToTable("GroupValueHistory");
            e.HasOne<MarketSnapshot>().WithMany().HasForeignKey(p => p.SnapshotId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<ItemGroup>().WithMany().HasForeignKey(p => p.ItemGroupId).OnDelete(DeleteBehavior.Cascade);
        });

        // SQLite kann decimal nicht nativ sortieren/vergleichen; Speicherung als double reicht für Chaos-Werte.
        foreach (var property in modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetProperties())
                     .Where(p => p.ClrType == typeof(decimal)))
        {
            property.SetProviderClrType(typeof(double));
        }
    }
}
