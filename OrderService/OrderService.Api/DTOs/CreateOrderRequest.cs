using System.ComponentModel.DataAnnotations;

namespace OrderService.Api.DTOs;

public class CreateOrderRequest
{
    [Required]
    public decimal OrderTotalAmount { get; set; }

    [Required]
    public int CustomerReferenceId { get; set; }

    [Required]
    public int ProductReferenceId { get; set; }

    [Required]
    public int ProductQuantity { get; set; }

    [Required]
    public string CurrentOrderStatus { get; set; } = string.Empty;
}