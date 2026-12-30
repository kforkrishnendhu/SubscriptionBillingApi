using System.ComponentModel.DataAnnotations;
using SubscriptionBilling.Domain.Enums;

namespace SubscriptionBilling.Application.DTOs.Plans;
public class CreatePlanRequest
{
    [Required]
    [StringLength(100)]
    public string Name{get;set;}=string.Empty;
    [Range(0.01,100000)]
    public decimal Price{get;set;}
    [EnumDataType(typeof(BillingCycle))]
    public BillingCycle BillingCycle{get;set;}

}