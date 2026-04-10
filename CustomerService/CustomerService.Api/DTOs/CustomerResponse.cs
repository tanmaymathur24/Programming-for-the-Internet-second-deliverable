namespace CustomerService.Api.DTOs;

public class CustomerResponse
{
    public int CustomerReferenceNumber { get; set; }

    public string CustomerFullName { get; set; } = string.Empty;

    public string CustomerEmailAddress { get; set; } = string.Empty;

    public string? CustomerPhoneNumber { get; set; }

    public DateTime CustomerCreatedDate { get; set; }
}