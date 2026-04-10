namespace ProductService.Api.DTOs;

public class ProductResponse
{
    public int ProductReferenceNumber { get; set; }

    public string ProductTitle { get; set; } = string.Empty;

    public string? ProductDetails { get; set; }

    public decimal ProductUnitPrice { get; set; }

    public int AvailableStockQuantity { get; set; }

    public int SupplierReferenceId { get; set; }

    public DateTime ProductCreatedDate { get; set; }
}