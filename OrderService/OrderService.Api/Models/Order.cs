using System.ComponentModel.DataAnnotations;

namespace OrderService.Api.Models;

public class Order
{
    [Key]
    public int Id { get; set; }

    [Required]
    public decimal Total { get; set; }

    [Required]
    public int CustomerId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Required]
    public int Quantity { get; set; }

    [Required]
    public string Status { get; set; } = "Created";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}