using GiftShop.Domain.Orders;

namespace GiftShop.Tests.Orders;

public class PlaceOrderTests
{
    private static readonly OrderLine[] _lines = [new("SOCKS-42", 2, 9.99m)];

    [Test]
    public async Task Place_WhenValid_ShouldCreateOrder()
    {
        var result = Order.Place("john.doe@example.com", _lines);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value?.Status).IsEqualTo(OrderStatus.Placed);
        await Assert.That(result.Value?.Total).IsEqualTo(19.98m);
    }

    [Test]
    public async Task Place_WhenEmailIsInvalid_ShouldFail()
    {
        var result = Order.Place("john.doe", _lines);

        await Assert.That(result.Error).IsEqualTo(OrderErrors.InvalidEmail);
    }

    [Test]
    public async Task Place_WhenThereAreNoLines_ShouldFail()
    {
        var result = Order.Place("john.doe@example.com", []);

        await Assert.That(result.Error).IsEqualTo(OrderErrors.NoLines);
    }

    [Test]
    [Arguments(0)]
    [Arguments(-1)]
    public async Task Place_WhenQuantityIsNotPositive_ShouldFail(int quantity)
    {
        OrderLine[] lines = [new("SOCKS-42", quantity, 9.99m)];

        var result = Order.Place("john.doe@example.com", lines);

        await Assert.That(result.Error).IsEqualTo(OrderErrors.InvalidQuantity);
    }
}
