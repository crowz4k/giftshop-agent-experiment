using GiftShop.Domain.Orders;

namespace GiftShop.Api.Orders;

public sealed record OrderLineRequest(string Sku, int Quantity, decimal UnitPrice);

public sealed record PlaceOrderRequest(string CustomerEmail, IReadOnlyList<OrderLineRequest> Lines);

public sealed record OrderResponse(Guid Id, string CustomerEmail, string Status, decimal Total, DateTime PlacedAt)
{
    public static OrderResponse From(Order order) =>
        new(order.Id, order.CustomerEmail, order.Status.ToString(), order.Total, order.PlacedAt);
}
