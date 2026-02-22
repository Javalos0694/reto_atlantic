using Microsoft.EntityFrameworkCore;

namespace EventService.Infrastructure.Persistence;

public class EventDbContext : DbContext
{
    public EventDbContext(DbContextOptions<EventDbContext> options) : base(options) { }

    public DbSet<EventEntity> Events => Set<EventEntity>();
    public DbSet<ZoneEntity> Zones => Set<ZoneEntity>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EventEntity>(e =>
        {
            e.ToTable("Events");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(500);
            e.Property(x => x.Location).IsRequired().HasMaxLength(500);
            e.HasMany(x => x.Zones)
                .WithOne(x => x.Event)
                .HasForeignKey(x => x.EventId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ZoneEntity>(z =>
        {
            z.ToTable("Zones");
            z.HasKey(x => x.Id);
            z.Property(x => x.Name).IsRequired().HasMaxLength(200);
            z.Property(x => x.Price).HasPrecision(18, 2);
            z.Property(x => x.Capacity).IsRequired();
        });

        modelBuilder.Entity<OutboxMessage>(o =>
        {
            o.ToTable("OutboxMessages");
            o.HasKey(x => x.MessageId);
            o.Property(x => x.Type).IsRequired().HasMaxLength(200);
            o.Property(x => x.Payload).IsRequired();
        });
    }
}
