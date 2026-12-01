using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using Ticketmaster.BuildingBlocks.Data;

namespace PaymentService.Infra.Data
{
    public class PaymentDbContext : AppDbContextBase
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options)
        {
        }

        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Payment>(e =>
            {
                e.ToTable("Payments");
                e.HasKey(x => x.Id);
                e.Property(x => x.Amount).HasPrecision(12, 2);
                e.Property(x => x.DeclineCode).HasMaxLength(100);
                e.HasIndex(x => x.OrderId).IsUnique();
            });
        }
    }
}
