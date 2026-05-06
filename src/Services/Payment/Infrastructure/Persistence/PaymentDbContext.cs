// ── DbContext ─────────────────────────────────────────────────────────────────
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Payment.Infrastructure.Messaging;

public class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> opts) : base(opts) { }
    public DbSet<Domain.Aggregates.Payment> Payments => Set<Domain.Aggregates.Payment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Domain.Aggregates.Payment>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Currency).HasMaxLength(3);
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            e.Property(x => x.Status).HasConversion<string>();
        });
    }
}
