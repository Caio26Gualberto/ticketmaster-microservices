using EventService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Ticketmaster.BuildingBlocks.Data;

namespace EventService.Infra.Data
{
    public class EventDbContext : AppDbContextBase
    {
        public EventDbContext(DbContextOptions<EventDbContext> options) : base(options)
        {
        }

        public DbSet<Event> Events => Set<Event>();
        public DbSet<TicketCategory> TicketCategories => Set<TicketCategory>();
        public DbSet<Ticket> Tickets => Set<Ticket>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Event>(e =>
            {
                e.ToTable("Events");
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(200).IsRequired();
                e.Property(x => x.Venue).HasMaxLength(200).IsRequired();
                e.HasIndex(x => x.StartsAt);

                e.HasMany(x => x.Categories)
                    .WithOne()
                    .HasForeignKey(x => x.EventId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TicketCategory>(e =>
            {
                e.ToTable("TicketCategories");
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(100).IsRequired();
                e.Property(x => x.Price).HasPrecision(10, 2);
                e.HasIndex(x => new { x.EventId, x.Name })
                    .IsUnique()
                    .HasFilter("\"IsDeleted\" = false");

                e.HasMany(x => x.Tickets)
                    .WithOne()
                    .HasForeignKey(x => x.TicketCategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Ticket>(e =>
            {
                e.ToTable("Tickets");
                e.HasKey(x => x.Id);
                e.Property(x => x.Status).IsRequired();

                e.HasIndex(x => x.TicketCategoryId)
                    .HasDatabaseName("IX_Tickets_TicketCategoryId_Available")
                    .HasFilter("\"Status\" = 1 AND \"IsDeleted\" = false");

                e.HasIndex(x => new { x.TicketCategoryId, x.Status });

                e.HasIndex(x => x.OrderId)
                    .HasFilter("\"OrderId\" IS NOT NULL");

                e.HasIndex(x => x.ExpiresAt)
                    .HasFilter("\"Status\" = 2");
            });
        }
    }
}
