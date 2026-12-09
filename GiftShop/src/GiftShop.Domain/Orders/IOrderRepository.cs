namespace GiftShop.Domain.Orders;

public interface IOrderRepository
{
    Task<Order?> FindAsync(Guid id, CancellationToken ct);

    Task SaveAsync(Order order, CancellationToken ct);
}
