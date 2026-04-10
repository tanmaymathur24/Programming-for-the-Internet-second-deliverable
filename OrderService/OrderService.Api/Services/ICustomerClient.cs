// customer service communication
public interface ICustomerClient
{
    // check if customer exists by id
    Task<bool> CustomerExistsAsync(int customerId);
}
