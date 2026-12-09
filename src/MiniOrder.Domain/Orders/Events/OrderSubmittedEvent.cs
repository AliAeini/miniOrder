namespace MiniOrder.Domain.Orders.Events;

public record OrderSubmittedEvent(Guid OrderId, decimal TotalAmount, DateTime OccurredAt);