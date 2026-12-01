using Microsoft.EntityFrameworkCore;
using Ticketmaster.BuildingBlocks.Domain;

namespace Ticketmaster.BuildingBlocks.Data
{
    public abstract class AppDbContextBase : DbContext
    {
        protected AppDbContextBase(DbContextOptions options) : base(options)
        {
        }

        public override int SaveChanges()
        {
            ApplyAuditing();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditing();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditing()
        {
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<EntityBase>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = now;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = now;

                        if (entry.Entity.IsDeleted && entry.Entity.DeletedAt is null)
                            entry.Entity.DeletedAt = now;
                        break;
                }
            }
        }
    }
}
