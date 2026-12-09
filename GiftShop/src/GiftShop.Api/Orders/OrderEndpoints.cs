using GiftShop.Domain.Orders;

namespace GiftShop.Api.Orders;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/orders");

        group.MapPost("/", PlaceAsync);
        group.MapGet("/{id:guid}", GetAsync);
        group.MapPost("/{id:guid}/ship", ShipAsync);

        return app;
    }

    private static async Task<IResult> PlaceAsync(
        PlaceOrderRequest request,
        IOrderRepository orders,
        CancellationToken ct)
    {
        var lines = request.Lines
            .Select(line => new OrderLine(line.Sku, line.Quantity, line.UnitPrice))
            .ToList();

        var result = Order.Place(request.CustomerEmail, lines);
        if (!result.IsSuccess)
        {
            return result.Error.ToProblem();
        }

        await orders.SaveAsync(result.Value, ct);
        return TypedResults.Created($"/orders/{result.Value.Id}", OrderResponse.From(result.Value));
    }

    private static async Task<IResult> GetAsync(Guid id, IOrderRepository orders, CancellationToken ct)
    {
        var order = await orders.FindAsync(id, ct);
        return order is null
            ? OrderErrors.NotFound.ToProblem()
            : TypedResults.Ok(OrderResponse.From(order));
    }

    private static async Task<IResult> ShipAsync(Guid id, IOrderRepository orders, CancellationToken ct)
    {
        var order = await orders.FindAsync(id, ct);
        if (order is null)
        {
            return TypedResults.NotFound();
        }

        try
        {
            order.Ship();
        }
        catch (InvalidOperationException ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }

        await orders.SaveAsync(order, ct);
        return TypedResults.Ok(OrderResponse.From(order));
    }
}
