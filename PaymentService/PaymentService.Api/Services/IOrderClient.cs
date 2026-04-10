// interface for order service communication
public interface IOrderClient
{
    // check by id
    Task<bool> OrderExistsAsync(int orderId);
}