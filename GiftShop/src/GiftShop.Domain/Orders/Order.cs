using System.Diagnostics.CodeAnalysis;

namespace GiftShop.Domain.Orders;

public sealed class Order
{
    private Order(Guid id, string customerEmail, IReadOnlyList<OrderLine> lines, DateTime placedAt)
    {
        Id = id;
        CustomerEmail = customerEmail;
        Lines = lines;
        PlacedAt = placedAt;
        Status = OrderStatus.Placed;
    }

    public Guid Id { get; }

    public string CustomerEmail { get; }

    public IReadOnlyList<OrderLine> Lines { get; }

    public OrderStatus Status { get; private set; }

    public DateTime PlacedAt { get; }

    public DateTime? ShippedAt { get; private set; }

    public decimal Total => Lines.Sum(line => line.UnitPrice * line.Quantity);

    [SuppressMessage("ApiDesign", "RS0030", Justification = "Old code that reads the clock directly. Do not copy it.")]
    public static Result<Order> Place(string customerEmail, IReadOnlyList<OrderLine> lines)
    {
        if (string.IsNullOrWhiteSpace(customerEmail) || !customerEmail.Contains('@'))
        {
            return OrderErrors.InvalidEmail;
        }

        if (lines.Count == 0)
        {
            return OrderErrors.NoLines;
        }

        if (lines.Any(line => line.Quantity <= 0))
        {
            return OrderErrors.InvalidQuantity;
        }

        return new Order(Guid.CreateVersion7(), customerEmail, lines, DateTime.UtcNow);
    }

    [SuppressMessage("ApiDesign", "RS0030", Justification = "Old code that reads the clock directly. Do not copy it.")]
    public void Ship()
    {
        if (Status == OrderStatus.Shipped)
        {
            throw new InvalidOperationException("Order is already shipped.");
        }

        Status = OrderStatus.Shipped;
        ShippedAt = DateTime.UtcNow;
    }
}
