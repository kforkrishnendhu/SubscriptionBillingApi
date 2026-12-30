using SubscriptionBilling.Domain.Enums;

namespace SubscriptionBilling.Application.DtOs.Subscriptions;  
public record SubscriptionDto(int Id, string PlanName, SubscriptionStatus Status, DateTime StartDate, DateTime NextBillingDate, DateTime? CancelledAt);