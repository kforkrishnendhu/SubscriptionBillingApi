using SubscriptionBilling.Domain.Enums;

namespace SubscriptionBilling.Domain.Entities;
public class SubscriptionPlan
{
    public int Id{get;set;}
    public string Name{get;set;}=string.Empty; // Bascis, Premium, Enterprise
    public decimal Price{get;set;}
    public BillingCycle BillingCycle{get;set;}
    public bool IsActive{get;set;}=true;
    public List<Subscription> Subscriptions{get;set;}=new();
}