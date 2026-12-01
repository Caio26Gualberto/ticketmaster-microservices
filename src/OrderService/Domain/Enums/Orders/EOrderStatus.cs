namespace OrderService.Domain.Enums.Orders
{
    public enum EOrderStatus
    {
        Pending = 1,
        AwaitingPayment = 2,
        Confirmed = 3,
        Rejected = 4,
        Cancelled = 5
    }
}
