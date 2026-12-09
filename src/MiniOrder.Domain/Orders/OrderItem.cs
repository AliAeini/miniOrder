using MiniOrder.Domain.Common;
using MiniOrder.Domain.Exceptions;

namespace MiniOrder.Domain.Orders;

public class OrderItem : Entity
{
    public Guid OrderId { get; private set; }
    public string ProductName { get; private set; } = default!;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    public decimal LineTotal => UnitPrice * Quantity;

    private OrderItem() { }

    internal OrderItem(string productName, decimal unitPrice, int quantity)
    {
        if (string.IsNullOrWhiteSpace(productName)) throw new DomainException("Product name is required.");
        if (unitPrice <= 0) throw new DomainException("Unit price must be greater than zero.");
        if (quantity <= 0) throw new DomainException("Quantity must be greater than zero.");

        Id = Guid.NewGuid();
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}