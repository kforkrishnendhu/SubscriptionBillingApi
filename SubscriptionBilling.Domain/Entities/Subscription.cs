using SubscriptionBilling.Domain.Enums;
namespace SubscriptionBilling.Domain.Entities;

public class Subscription
{
    public int Id{get;set;}
    public int CustomerId{get;set;}
    public Customer Customer{get;set;}=null;
    public int SubscriptionPlanId{get;set;}
    public SubscriptionPlan SubscriptionPlan{get;set;}=null;
    public SubscriptionStatus Status{get;set;}=SubscriptionStatus.Active;
    public DateTime StartDate{get;set;}=DateTime.UtcNow;
    public DateTime NextBillingDate{get;set;}
    public DateTime? CancelledAt{get;set;}
    public string? PaymentMethodId { get; set; } // provider's saved payment method, used for renewals
    public List<Payment> Payments{get;set;}=new();
}