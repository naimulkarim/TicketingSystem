using EventCatalog.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace EventCatalog.Application;

public class EventCatalogDbContext : DbContext
{
    public EventCatalogDbContext(DbContextOptions<EventCatalogDbContext> options) : base(options) { }

    public DbSet<Event> Events => Set<Event>();
    public DbSet<SeatMap> SeatMaps => Set<SeatMap>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.Category).HasMaxLength(50);
            b.Property(x => x.Currency).HasMaxLength(3);
            b.Property(x => x.BasePrice).HasColumnType("decimal(18,2)");
            b.HasMany(x => x.Seats).WithOne().HasForeignKey(s => s.EventId);
        });

        modelBuilder.Entity<SeatMap>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.SeatNumber).HasMaxLength(20);
            b.Property(x => x.Price).HasColumnType("decimal(18,2)");
        });
    }
}
