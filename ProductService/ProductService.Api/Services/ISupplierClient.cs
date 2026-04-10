//interface for supplier service
public interface ISupplierClient
{
    // check if id is present
    Task<bool> SupplierExistsAsync(int supplierId);
}