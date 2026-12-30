using SubscriptionBilling.Domain.Enums;

namespace SubscriptionBilling.Application.DTOs.Plans;
public record PlanDto(int Id, string Name, decimal Price, BillingCycle BillingCycle, bool IsActive);