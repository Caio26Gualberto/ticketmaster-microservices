using EventService.Domain.Enums.Tickets;
using Ticketmaster.BuildingBlocks.Domain;

namespace EventService.Domain.Entities
{
    public class Ticket : EntityBase
    {
        public Guid TicketCategoryId { get; set; }
        public ETicketStatus Status { get; set; } = ETicketStatus.Available;
        public Guid? OrderId { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime? SoldAt { get; set; }
    }
}
