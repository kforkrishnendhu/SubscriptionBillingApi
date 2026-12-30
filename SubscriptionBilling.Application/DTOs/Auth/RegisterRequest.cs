using System.ComponentModel.DataAnnotations;

namespace SubscriptionBilling.Application.DTOs.Auth;

public class RegisterRequest
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [StringLength(255)]
    public string Password { get; set; } = string.Empty;
}

