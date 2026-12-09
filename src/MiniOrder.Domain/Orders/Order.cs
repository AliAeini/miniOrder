using MiniOrder.Domain.Common;
using MiniOrder.Domain.Exceptions;
using MiniOrder.Domain.Orders.Events;

namespace MiniOrder.Domain.Orders;

public class Order : Entity
{
    private readonly List<OrderItem> _items = new();
    private readonly List<object> _domainEvents = new();

    public string CustomerName { get; private set; } = default!;
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();
    public decimal TotalAmount => _items.Sum(i => i.LineTotal);

    private Order() { }

    public Order(string customerName)
    {
        if (string.IsNullOrWhiteSpace(customerName)) throw new DomainException("Customer name is required.");
        Id = Guid.NewGuid();
        CustomerName = customerName;
    }

    public void AddItem(string productName, decimal unitPrice, int quantity)
    {
        if (Status != OrderStatus.Draft) throw new DomainException("Cannot modify a submitted order.");
        _items.Add(new OrderItem(productName, unitPrice, quantity));
    }

    public void Submit()
    {
        if (Status != OrderStatus.Draft) throw new DomainException("Only draft orders can be submitted.");
        if (!_items.Any()) throw new DomainException("Cannot submit an empty order.");

        Status = OrderStatus.Submitted;
        _domainEvents.Add(new OrderSubmittedEvent(Id, TotalAmount, DateTime.UtcNow));
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}