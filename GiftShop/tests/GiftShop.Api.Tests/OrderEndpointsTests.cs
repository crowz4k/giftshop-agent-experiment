using System.Net;
using System.Net.Http.Json;
using GiftShop.Api.Orders;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GiftShop.Api.Tests;

public class OrderEndpointsTests
{
    private static readonly PlaceOrderRequest _validOrder =
        new("john.doe@example.com", [new OrderLineRequest("SOCKS-42", 2, 9.99m)]);

    [ClassDataSource<WebApplicationFactory<Program>>(Shared = SharedType.PerTestSession)]
    public required WebApplicationFactory<Program> Factory { get; init; }

    [Test]
    public async Task Place_WhenValid_ShouldReturnCreatedOrder()
    {
        using var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/orders", _validOrder);
        var order = await response.Content.ReadFromJsonAsync<OrderResponse>();

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.Created);
        await Assert.That(order?.Status).IsEqualTo("Placed");
    }

    [Test]
    public async Task Place_WhenEmailIsInvalid_ShouldReturnBadRequest()
    {
        using var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/orders", _validOrder with { CustomerEmail = "john.doe" });

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task Get_WhenOrderDoesNotExist_ShouldReturnNotFound()
    {
        using var client = Factory.CreateClient();

        var response = await client.GetAsync($"/orders/{Guid.NewGuid()}");

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Ship_WhenPlaced_ShouldReturnShippedOrder()
    {
        using var client = Factory.CreateClient();
        var placed = await client.PostAsJsonAsync("/orders", _validOrder);
        var order = await placed.Content.ReadFromJsonAsync<OrderResponse>();

        var response = await client.PostAsync($"/orders/{order?.Id}/ship", null);
        var shipped = await response.Content.ReadFromJsonAsync<OrderResponse>();

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await Assert.That(shipped?.Status).IsEqualTo("Shipped");
    }
}
