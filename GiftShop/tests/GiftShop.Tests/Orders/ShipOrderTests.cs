using GiftShop.Domain.Orders;

namespace GiftShop.Tests.Orders;

public class ShipOrderTests
{
    private static Order PlacedOrder()
    {
        var result = Order.Place("john.doe@example.com", [new OrderLine("SOCKS-42", 1, 9.99m)]);
        return result.Value ?? throw new InvalidOperationException("Test order should be valid.");
    }

    [Test]
    public async Task Ship_WhenPlaced_ShouldMarkOrderAsShipped()
    {
        var order = PlacedOrder();

        order.Ship();

        await Assert.That(order.Status).IsEqualTo(OrderStatus.Shipped);
        await Assert.That(order.ShippedAt).IsNotNull();
    }

    [Test]
    public async Task Ship_WhenAlreadyShipped_ShouldThrow()
    {
        var order = PlacedOrder();
        order.Ship();

        await Assert.That(order.Ship).Throws<InvalidOperationException>();
    }
}
