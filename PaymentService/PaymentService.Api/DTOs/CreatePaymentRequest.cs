using System.ComponentModel.DataAnnotations;

namespace PaymentService.Api.DTOs;

public class CreatePaymentRequest
{
    [Required]
    public int OrderReferenceId { get; set; }

    [Required]
    public decimal PaymentAmount { get; set; }

    [Required]
    public string SelectedPaymentMethod { get; set; } = string.Empty;

    [Required]
    public string CurrentPaymentStatus { get; set; } = string.Empty;
}