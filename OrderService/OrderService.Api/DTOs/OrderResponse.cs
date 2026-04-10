namespace OrderService.Api.DTOs;

public class OrderResponse
{
    public int OrderReferenceNumber { get; set; }

    public decimal OrderTotalAmount { get; set; }

    public int CustomerReferenceId { get; set; }

    public int ProductReferenceId { get; set; }

    public int ProductQuantity { get; set; }

    public string CurrentOrderStatus { get; set; } = string.Empty;

    public DateTime OrderCreatedDate { get; set; }
}