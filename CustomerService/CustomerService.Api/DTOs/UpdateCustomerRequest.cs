using System.ComponentModel.DataAnnotations;

namespace CustomerService.Api.DTOs;

public class UpdateCustomerRequest
{
    [Required]
    public string CustomerFullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string CustomerEmailAddress { get; set; } = string.Empty;

    [Phone]
    public string? CustomerPhoneNumber { get; set; }
}