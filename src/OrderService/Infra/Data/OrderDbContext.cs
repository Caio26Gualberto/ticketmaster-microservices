using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using Ticketmaster.BuildingBlocks.Data;

namespace OrderService.Infra.Data
{
    public class OrderDbContext : AppDbContextBase
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderTicket> OrderTickets => Set<OrderTicket>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>(e =>
            {
                e.ToTable("Orders");
                e.HasKey(x => x.Id);
                e.Property(x => x.CustomerEmail).HasMaxLength(254).IsRequired();
                e.Property(x => x.UnitPrice).HasPrecision(10, 2);
                e.Property(x => x.TotalAmount).HasPrecision(12, 2);
                e.Property(x => x.FailureCode).HasMaxLength(100);
                e.HasIndex(x => x.CustomerEmail);
                e.HasIndex(x => x.Status);

                e.HasMany(x => x.Tickets)
                    .WithOne()
                    .HasForeignKey(x => x.OrderId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<OrderTicket>(e =>
            {
                e.ToTable("OrderTickets");
                e.HasKey(x => x.Id);
                e.HasIndex(x => new { x.OrderId, x.TicketId }).IsUnique();
                e.HasIndex(x => x.TicketId);
            });
        }
    }
}
