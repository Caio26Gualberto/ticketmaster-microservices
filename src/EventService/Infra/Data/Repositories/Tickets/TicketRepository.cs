using EventService.Application.Tickets.Interfaces;
using EventService.Domain.Entities;
using EventService.Domain.Enums.Tickets;
using Microsoft.EntityFrameworkCore;
using Ticketmaster.BuildingBlocks.Data;
using Ticketmaster.BuildingBlocks.Repository;

namespace EventService.Infra.Data.Repositories.Tickets
{
    public class TicketRepository : Repository<Ticket>, ITicketRepository
    {
        public TicketRepository(AppDbContextBase context) : base(context)
        {
        }

        public async Task<Dictionary<Guid, int>> CountAvailableByCategoryAsync(IEnumerable<Guid> categoryIds, CancellationToken ct = default)
        {
            var ids = categoryIds.Distinct().ToList();

            if (ids.Count == 0)
                return [];

            return await _dbSet
                .Where(t => ids.Contains(t.TicketCategoryId)
                    && !t.IsDeleted
                    && t.Status == ETicketStatus.Available)
                .GroupBy(t => t.TicketCategoryId)
                .Select(g => new { CategoryId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CategoryId, x => x.Count, ct);
        }
    }
}
