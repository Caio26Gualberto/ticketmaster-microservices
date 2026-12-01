using OrderService.Domain.Enums.Orders;
using Ticketmaster.BuildingBlocks.Domain;

namespace OrderService.Domain.Entities
{
    public class Order : EntityBase
    {
        public string CustomerEmail { get; set; } = string.Empty;
        public Guid EventId { get; set; }
        public Guid TicketCategoryId { get; set; }
        public int Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? TotalAmount { get; set; }
        public EOrderStatus Status { get; set; } = EOrderStatus.Pending;
        public string? FailureCode { get; set; }
        public DateTime? ReservationExpiresAt { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public List<OrderTicket> Tickets { get; set; } = [];
    }
}
