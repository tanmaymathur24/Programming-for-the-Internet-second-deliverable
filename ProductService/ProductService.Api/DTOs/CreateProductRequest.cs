using System.ComponentModel.DataAnnotations;

namespace ProductService.Api.DTOs;

public class CreateProductRequest
{
    [Required]
    public string ProductTitle { get; set; } = string.Empty;

    public string? ProductDetails { get; set; }

    [Required]
    public decimal ProductUnitPrice { get; set; }

    [Required]
    public int AvailableStockQuantity { get; set; }

    [Required]
    public int SupplierReferenceId { get; set; }
}