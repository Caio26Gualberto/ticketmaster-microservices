using PaymentService.Domain.Enums.Payments;
using Ticketmaster.BuildingBlocks.Domain;

namespace PaymentService.Domain.Entities
{
    public class Payment : EntityBase
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public EPaymentStatus Status { get; set; } = EPaymentStatus.Pending;
        public string? DeclineCode { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public DateTime? RefundedAt { get; set; }
    }
}
