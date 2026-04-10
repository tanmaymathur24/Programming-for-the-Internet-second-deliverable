using System.ComponentModel.DataAnnotations;

namespace ProductService.Api.Models;

public class Product
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public decimal Price { get; set; }

    [Required]
    public int Stock { get; set; }
    public int SupplierId { get; set; }  // link to Supplier

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}