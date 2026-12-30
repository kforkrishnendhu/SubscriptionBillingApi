using System.ComponentModel.DataAnnotations;
namespace SubscriptionBilling.Application.DTOs.Subscriptions;

public class SubscribeRequest
{
    [Range(1,int.MaxValue)]
    public int PlanId { get; set; }
    [Required]
    public string PaymentMethodId { get; set; } = string.Empty;
}