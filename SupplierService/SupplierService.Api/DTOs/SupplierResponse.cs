namespace SupplierService.Api.DTOs;

public class SupplierResponse
{
    public int SupplierReferenceNumber { get; set; }

    public string SupplierCompanyName { get; set; } = string.Empty;

    public string? SupplierEmailAddress { get; set; }

    public string? SupplierPhoneNumber { get; set; }

    public string? SupplierBusinessAddress { get; set; }

    public DateTime SupplierCreatedDate { get; set; }
}