using System.ComponentModel.DataAnnotations;

namespace SupplierService.Api.DTOs;

public class UpdateSupplierRequest
{
    [Required]
    public string SupplierCompanyName { get; set; } = string.Empty;

    [EmailAddress]
    public string? SupplierEmailAddress { get; set; }

    [Phone]
    public string? SupplierPhoneNumber { get; set; }

    public string? SupplierBusinessAddress { get; set; }
}