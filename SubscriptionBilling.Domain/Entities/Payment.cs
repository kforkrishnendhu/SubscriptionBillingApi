using SubscriptionBilling.Domain.Enums;

namespace SubscriptionBilling.Domain.Entities;

public class Payment
{
    public int Id{get;set;}
    public int SUbscriptionId{get;set;}
    public Subscription Subscription{get;set;}=null;
    public decimal Amount{get;set;}
    public PaymentStatus Status{get;set;}=PaymentStatus.Pending;
    public string? ProviderTransactionId{get;set;}
    public DateTime AttemptedAt{get;set;}=DateTime.UtcNow;
    public string? FailureReason{get;set;}

}