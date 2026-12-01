using Ticketmaster.BuildingBlocks.Domain;

namespace EventService.Domain.Entities
{
    public class TicketCategory : EntityBase
    {
        public Guid EventId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int TotalQuantity { get; set; }
        public List<Ticket> Tickets { get; set; } = [];
    }
}
