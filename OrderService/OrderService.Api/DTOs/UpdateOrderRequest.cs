using System.ComponentModel.DataAnnotations;

namespace OrderService.Api.DTOs;

public class UpdateOrderRequest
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