using Ticketmaster.BuildingBlocks.Domain;

namespace OrderService.Domain.Entities
{
    public class OrderTicket : EntityBase
    {
        public Guid OrderId { get; set; }
        public Guid TicketId { get; set; }
    }
}
