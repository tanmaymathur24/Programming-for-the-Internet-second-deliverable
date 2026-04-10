namespace PaymentService.Api.DTOs;

public class PaymentResponse
{
    public int PaymentReferenceNumber { get; set; }

    public int OrderReferenceId { get; set; }

    public decimal PaymentAmount { get; set; }

    public string SelectedPaymentMethod { get; set; } = string.Empty;

    public string CurrentPaymentStatus { get; set; } = string.Empty;

    public DateTime PaymentCreatedDate { get; set; }
}