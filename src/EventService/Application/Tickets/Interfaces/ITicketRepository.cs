using EventService.Domain.Entities;
using Ticketmaster.BuildingBlocks.Repository;

namespace EventService.Application.Tickets.Interfaces
{
    public interface ITicketRepository : IRepository<Ticket>
    {
        Task<Dictionary<Guid, int>> CountAvailableByCategoryAsync(IEnumerable<Guid> categoryIds, CancellationToken ct = default);
    }
}
