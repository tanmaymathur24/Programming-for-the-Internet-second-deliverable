//for product service communication
public interface IProductClient
{
    //check if product exists by Id
    Task<bool> ProductExistsAsync(int productId);
}