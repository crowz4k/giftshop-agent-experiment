namespace GiftShop.Domain.Orders;

public static class OrderErrors
{
    public static readonly Error NotFound =
        new("orders.not_found", "Order was not found.", ErrorKind.NotFound);

    public static readonly Error InvalidEmail =
        new("orders.invalid_email", "Customer email is not valid.");

    public static readonly Error NoLines =
        new("orders.no_lines", "An order needs at least one line.");

    public static readonly Error InvalidQuantity =
        new("orders.invalid_quantity", "Quantity must be greater than zero.");
}
